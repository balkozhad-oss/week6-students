using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Week6.Migrations;

[DbContext(typeof(SchoolDb))]
public class SchoolDbModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.22");

        modelBuilder.Entity("Week6.Student", student =>
        {
            student.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            student.Property<string>("FirstName").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            student.Property<string>("LastName").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            student.Property<string>("Specialty").IsRequired().HasMaxLength(120).HasColumnType("TEXT");
            student.Property<string>("ProfileImagePath").HasColumnType("TEXT");
            student.HasKey("Id");
            student.ToTable("Students");
        });
    }
}
