using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebAppCleanArch.Application.Students;
using WebAppCleanArch.Application.Courses;
using WebAppCleanArch.Domain.Interfaces;
using WebAppCleanArch.Infrastructure.Data;
using WebAppCleanArch.Infrastructure.Persistence.Context;
using WebAppCleanArch.Application.Attendances;

namespace WebAppCleanArch.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    // Register DbContext
    services.AddDbContext<ApplicationDbContext>(options =>
      options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection")));

    // Register Repositories
    services.AddScoped<IStudentRepository, StudentRepository>();
    services.AddScoped<ICourseRepository, CourseRepository>();
    services.AddScoped<IAttendanceRepository, AttendanceRepository>();

    // Register Services
    services.AddScoped<StudentService>();
    services.AddScoped<CourseService>();
    services.AddScoped<AttendanceService>();

    return services;
  }
}