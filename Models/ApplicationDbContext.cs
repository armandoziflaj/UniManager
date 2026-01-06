using Microsoft.EntityFrameworkCore;

namespace ProjectModelViewController.Models;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public  DbSet<Student> Students { get; set; }
    public  DbSet<Professor> Professors { get; set; }
    public  DbSet<Course> Courses { get; set; }
    public  DbSet<User> Users { get; set; }
    public  DbSet<CourseHasStudent> CourseHasStudents { get; set; }
    public  DbSet<Secretary> Secretaries { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CourseHasStudent>()
            .HasKey(cs => new { cs.CourseId, cs.StudentsRegistrationNumber });
    }
}
