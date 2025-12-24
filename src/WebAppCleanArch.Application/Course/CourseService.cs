using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Domain.Interfaces;

namespace WebAppCleanArch.Application.Courses;

public class CourseService
{
  private readonly ICourseRepository _repository;

  public CourseService(ICourseRepository repository)
  {
    _repository = repository;
  }

  public Task<List<Course>> GetAllAsync()
    => _repository.GetAllAsync();

  public Task<Course?> GetByIdAsync(int id)
    => _repository.GetByIdAsync(id);

  public Task<Course?> GetDetailsAsync(int id)
    => _repository.GetWithEnrollmentsAsync(id);

  public Task CreateAsync(Course course)
    => _repository.AddAsync(course);

  public async Task UpdateAsync(Course course)
  {
    if (!await _repository.ExistsAsync(course.Id))
      throw new KeyNotFoundException("Course not found");

    await _repository.UpdateAsync(course);
  }

  public Task DeleteAsync(int id)
    => _repository.DeleteAsync(id);

  public async Task EnrollStudentsAsync(int courseId, List<int> studentIds)
  {
    if (!await _repository.ExistsAsync(courseId))
      throw new KeyNotFoundException("Course not found");

    foreach (var studentId in studentIds)
    {
      bool alreadyEnrolled = await _repository.IsStudentEnrolledAsync(courseId, studentId);

      if (!alreadyEnrolled)
      {
        await _repository.EnrollStudentAsync(courseId, studentId);
      }
    }
  }
}