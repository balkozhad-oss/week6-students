using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Week6.Migrations;

[DbContext(typeof(SchoolDb))]
[Migration("20261204000100_InitialStudents")]
public class InitialStudents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Specialty = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Students", s => s.Id));

        migrationBuilder.InsertData(
            table: "Students",
            columns: new[] { "Id", "FirstName", "LastName", "Specialty" },
            columnTypes: new[] { "INTEGER", "TEXT", "TEXT", "TEXT" },
            values: new object[,]
            {
                { 1, "Айбар", "Сәрсен", "Ақпараттық жүйелер" },
                { 2, "Аружан", "Омар", "Ақпараттық жүйелер" },
                { 3, "Дана", "Әли", "Ақпараттық жүйелер" },
                { 4, "Ернар", "Марат", "Ақпараттық жүйелер" },
                { 5, "Әсел", "Сапар", "Ақпараттық жүйелер" },
                { 6, "Мирас", "Нұрлан", "Ақпараттық жүйелер" },
                { 7, "Іңкәр", "Аман", "Информатика" }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropTable("Students");
}

[DbContext(typeof(SchoolDb))]
[Migration("20261204000200_AddStudentProfileImagePath")]
public class AddStudentProfileImagePath : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
        => migrationBuilder.AddColumn<string>(
            name: "ProfileImagePath", table: "Students", type: "TEXT", nullable: true);

    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropColumn(name: "ProfileImagePath", table: "Students");
}
