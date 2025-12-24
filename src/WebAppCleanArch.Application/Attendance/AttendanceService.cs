using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Domain.Interfaces;

namespace WebAppCleanArch.Application.Attendances;

public class AttendanceService
{
  private readonly IAttendanceRepository _repository;

  public AttendanceService(IAttendanceRepository repository)
  {
    _repository = repository;
  }

  public Task<List<Attendance>> GetAllAsync()
    => _repository.GetAllAsync();

  public Task<Attendance?> GetByIdAsync(int id)
    => _repository.GetByIdAsync(id);

  public Task CreateAsync(Attendance attendance)
    => _repository.AddAsync(attendance);

  public async Task UpdateAsync(Attendance attendance)
  {
    if (!await _repository.ExistsAsync(attendance.Id))
      throw new KeyNotFoundException("Attendance not found");

    await _repository.UpdateAsync(attendance);
  }

  public Task DeleteAsync(int id)
    => _repository.DeleteAsync(id);
}