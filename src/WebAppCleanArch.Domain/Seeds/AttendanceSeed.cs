using System.Reflection.Metadata;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Seeds;

public static class AttendanceSeed
{
  public static List<Attendance> Attendances()
  {
    List<Attendance> attendances = new List<Attendance>();

    return new List<Attendance>
    {
      new Attendance
          {
            Participant = "Alice",
            Date = DateTime.Today,
            Status = "Hadir",
            Notes = "On time"
          },
      new Attendance
          {
            Participant = "Bob",
            Date = DateTime.Today,
            Status = "Tidak Hadir",
            Notes = "Sakit"
          },
      new Attendance
          {
            Participant = "Charlie",
            Date = DateTime.Today,
            Status = "Hadir",
            Notes = "Terlambat"
          }
    };
  }
}