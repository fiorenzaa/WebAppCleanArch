using Microsoft.EntityFrameworkCore;
using WebAppCleanArch.Application.Common.Interfaces;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
  {
  }

  public DbSet<Student> Students { get; set; }
  public DbSet<Attendance> Attendances { get; set; }
  public DbSet<Course> Courses { get; set; }
  public DbSet<Enrollment> Enrollments { get; set; }

  public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    return base.SaveChangesAsync(cancellationToken);
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Konfigurasi relationships jika perlu
    modelBuilder.Entity<Enrollment>()
      .HasOne(e => e.Student)
      .WithMany(s => s.Enrollments)
      .HasForeignKey(e => e.StudentId);

    modelBuilder.Entity<Enrollment>()
      .HasOne(e => e.Course)
      .WithMany(c => c.Enrollments)
      .HasForeignKey(e => e.CourseId);

    // Atau bisa pakai ApplyConfigurationsFromAssembly
    // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }
}