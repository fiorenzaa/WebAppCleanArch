using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Interfaces;

public interface IStudentRepository
{
  Task<List<Student>> GetAllAsync();
  Task<Student?> GetByIdAsync(int id);
  Task<Student?> GetWithEnrollmentsAsync(int id);
  Task AddAsync(Student student);
  Task UpdateAsync(Student student);
  Task DeleteAsync(int id);
  Task<bool> ExistsAsync(int id);
}