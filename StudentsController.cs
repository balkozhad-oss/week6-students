using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using Week6;

public class StudentsController(SchoolDb db, IWebHostEnvironment environment) : Controller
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

    public IActionResult Create() => View(new Student());

    [HttpPost, ValidateAntiForgeryToken]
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
                var info = await Image.IdentifyAsync(input);
                string expectedFormat = extension == ".png" ? "PNG" : "JPEG";
                if (info.Metadata.DecodedImageFormat?.Name != expectedFormat ||
                    info.Width > 4096 || info.Height > 4096)
                {
                    ModelState.AddModelError(nameof(profileImage), "Сурет форматы кеңейтіміне сәйкес болуы және өлшемі 4096 × 4096 пиксельден аспауы керек.");
                    return View(student);
                }

                using var imageStream = profileImage.OpenReadStream();
                using var image = await Image.LoadAsync(imageStream);
                string folder = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
                Directory.CreateDirectory(folder);
                string fileName = Guid.NewGuid().ToString("N") + extension;
                storedFile = Path.Combine(folder, fileName);
                if (extension == ".png")
                    await image.SaveAsPngAsync(storedFile);
                else
                    await image.SaveAsJpegAsync(storedFile);

                student.ProfileImagePath = "/uploads/" + fileName;
            }
            catch (Exception error) when (error is UnknownImageFormatException or InvalidImageContentException or IOException or UnauthorizedAccessException)
            {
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
        catch (DbUpdateException)
        {
            DeleteAvatar(storedFile);
            student.ProfileImagePath = null;
            ModelState.AddModelError("", "Студентті сақтау мүмкін болмады. Қайта байқап көріңіз.");
            return View(student);
        }

        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    private static void DeleteAvatar(string? path)
    {
        if (path is not null)
            System.IO.File.Delete(path);
    }
}
