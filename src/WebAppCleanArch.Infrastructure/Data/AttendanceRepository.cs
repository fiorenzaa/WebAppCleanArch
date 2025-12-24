using Microsoft.EntityFrameworkCore;
using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Domain.Interfaces;
using WebAppCleanArch.Infrastructure.Persistence.Context;

namespace WebAppCleanArch.Infrastructure.Data;

public class AttendanceRepository : IAttendanceRepository
{
  private readonly ApplicationDbContext _context;

  public AttendanceRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public Task<List<Attendance>> GetAllAsync()
    => _context.Attendances.ToListAsync();

  public Task<Attendance?> GetByIdAsync(int id)
    => _context.Attendances.FindAsync(id).AsTask();

  public async Task AddAsync(Attendance attendance)
  {
    _context.Attendances.Add(attendance);
    await _context.SaveChangesAsync();
  }

  public async Task UpdateAsync(Attendance attendance)
  {
    _context.Update(attendance);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var attendance = await _context.Attendances.FindAsync(id);
    if (attendance != null)
    {
      _context.Attendances.Remove(attendance);
      await _context.SaveChangesAsync();
    }
  }

  public Task<bool> ExistsAsync(int id)
    => _context.Attendances.AnyAsync(e => e.Id == id);
}