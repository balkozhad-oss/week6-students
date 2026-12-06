using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SkiaSharp;
using Week6;

public class StudentsController(SchoolDb db, IWebHostEnvironment environment, ILogger<StudentsController> logger) : Controller
{
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        var search = searchString?.Trim() ?? "";
        var query = db.Students.AsNoTracking();
        if (search.Length > 0)
        {
            query = query.Where(s => s.FirstName.Contains(search)
                || s.LastName.Contains(search) || s.Specialty.Contains(search));
        }

        const int pageSize = 5;
        int count = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(count / (double)pageSize);
        int page = Math.Clamp(pageNumber, 1, Math.Max(totalPages, 1));
        var students = await query.OrderBy(s => s.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return View(new StudentList(students, search, page, totalPages));
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await db.Students.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);
        if (student is null)
            return NotFound();

        return View(student);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Student());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,Specialty")] Student student, IFormFile? profileImage)
    {
        if (!ModelState.IsValid)
            return View(student);

        string? storedFile = null;
        if (profileImage is not null)
        {
            const int maxBytes = 2 * 1024 * 1024;
            string extension = Path.GetExtension(profileImage.FileName).ToLowerInvariant();
            if (profileImage.Length is <= 0 or > maxBytes)
                ModelState.AddModelError(nameof(profileImage), "Суреттің көлемі 2 МБ-тан аспауы керек және файл бос болмауы тиіс.");
            if (extension is not (".jpg" or ".jpeg" or ".png"))
                ModelState.AddModelError(nameof(profileImage), "Тек JPG, JPEG және PNG файлдары қабылданады.");
            if (!ModelState.IsValid)
                return View(student);

            try
            {
                using var input = profileImage.OpenReadStream();
                using var codec = SKCodec.Create(input);
                var expectedFormat = extension == ".png" ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg;
                if (codec is null || codec.EncodedFormat != expectedFormat ||
                    codec.Info.Width > 4096 || codec.Info.Height > 4096)
                {
                    ModelState.AddModelError(nameof(profileImage), "Сурет форматы кеңейтіміне сәйкес болуы және өлшемі 4096 × 4096 пиксельден аспауы керек.");
                    return View(student);
                }

                var imageInfo = new SKImageInfo(codec.Info.Width, codec.Info.Height);
                using var bitmap = new SKBitmap(imageInfo);
                if (codec.GetPixels(imageInfo, bitmap.GetPixels()) != SKCodecResult.Success)
                {
                    ModelState.AddModelError(nameof(profileImage), "Суретті оқу мүмкін болмады.");
                    return View(student);
                }

                using var encoded = bitmap.Encode(expectedFormat, 90);
                if (encoded is null)
                    throw new IOException("Image encoding failed.");

                string folder = Path.Combine(environment.WebRootPath, "uploads");
                Directory.CreateDirectory(folder);
                string fileName = Guid.NewGuid().ToString("N") + extension;
                storedFile = Path.Combine(folder, fileName);
                await using (var output = System.IO.File.Open(storedFile, FileMode.CreateNew))
                    encoded.SaveTo(output);

                student.ProfileImagePath = "/uploads/" + fileName;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(error, "Avatar could not be saved.");
                DeleteAvatar(storedFile);
                ModelState.AddModelError(nameof(profileImage), "Суретті оқу немесе сақтау мүмкін болмады.");
                return View(student);
            }
        }

        try
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException error)
        {
            logger.LogError(error, "Student could not be created.");
            DeleteAvatar(storedFile);
            student.ProfileImagePath = null;
            ModelState.AddModelError("", "Студентті сақтау мүмкін болмады. Қайта байқап көріңіз.");
            return View(student);
        }

        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName(nameof(Edit)), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditConfirmed(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null)
            return NotFound();

        if (!await TryUpdateModelAsync(student, "", s => s.FirstName, s => s.LastName, s => s.Specialty))
            return View(student);

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null)
            return NotFound();

        db.Students.Remove(student);
        await db.SaveChangesAsync();
        if (student.ProfileImagePath is { } imagePath)
            DeleteAvatar(Path.Combine(environment.WebRootPath, "uploads", Path.GetFileName(imagePath)));

        return RedirectToAction(nameof(Index));
    }

    private void DeleteAvatar(string? path)
    {
        if (path is null)
            return;

        try
        {
            System.IO.File.Delete(path);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(error, "Could not clean up an avatar file.");
        }
    }
}
