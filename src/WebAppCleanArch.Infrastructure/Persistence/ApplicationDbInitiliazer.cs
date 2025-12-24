using WebAppCleanArch.Domain.Seeds;
using WebAppCleanArch.Infrastructure.Persistence.Context;

namespace WebAppCleanArch.Infrastructure.Persistence;

public class ApplicationDbInitializer
{
  public static void Initialize(ApplicationDbContext context)
  {
    var initializer = new ApplicationDbInitializer();
    initializer.SeedAsync(context).GetAwaiter().GetResult();
  }

  private async Task SeedAsync(ApplicationDbContext context)
  {
    context.Database.EnsureCreated();

    await SeedStudentAsync(context);
    await SeedCourseAsync(context);
    await SeedAttendanceAsync(context);
  }

  private async Task SeedStudentAsync(ApplicationDbContext context)
  {
    if (context.Students.Any()) return;

    var students = StudentSeed.Students();

    foreach (var item in students)
    {
      var student = await context.Students.FindAsync(item.Id);
      if (student == null)
      {
        context.Students.Add(item);
      }
    }
    await context.SaveChangesAsync();
  }

  private async Task SeedCourseAsync(ApplicationDbContext context)
  {
    if (context.Courses.Any()) return;

    var courses = CourseSeed.Courses();

    foreach (var item in courses)
    {
      var course = await context.Courses.FindAsync(item.Id);
      if (course == null)
      {
        context.Courses.Add(item);
      }
    }
    await context.SaveChangesAsync();
  }

  private async Task SeedAttendanceAsync(ApplicationDbContext context)
  {
    if (context.Attendances.Any()) return;

    var attendances = AttendanceSeed.Attendances();

    foreach (var item in attendances)
    {
      var attendance = await context.Attendances.FindAsync(item.Id);
      if (attendance == null)
      {
        context.Attendances.Add(item);
      }
    }
    await context.SaveChangesAsync();
  }
}