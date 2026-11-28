using ContosApp.Models;
using Microsoft.EntityFrameworkCore;

public class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
{
    public DbSet<Course> Course { get; set; } = default!;
    public DbSet<Student> Student { get; set; } = default!;
    public DbSet<Enrollment> Enrollment { get; set; } = default!;

}
