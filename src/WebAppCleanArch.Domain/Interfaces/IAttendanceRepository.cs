using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Interfaces;

public interface IAttendanceRepository
{
  Task<List<Attendance>> GetAllAsync();
  Task<Attendance?> GetByIdAsync(int id);
  Task AddAsync(Attendance attendance);
  Task UpdateAsync(Attendance attendance);
  Task DeleteAsync(int id);
  Task<bool> ExistsAsync(int id);
}