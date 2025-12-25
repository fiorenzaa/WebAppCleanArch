using System.Reflection.Metadata;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Seeds;

public static class CourseSeed
{
  public static List<Course> Courses()
  {
    List<Course> courses = new List<Course>();

    return new List<Course>
    {
      new Course
        {
          CourseName = "Algoritma Pemrograman",
          Lecturer = "Bunyamin, S.Kom, M.Kom.",
          Day = "Monday",
          Start = "13:00",
          End = "15:00",
          Place = "TULT 1201"
        },
      new Course
        {
          CourseName = "Sistem Basis Data",
          Lecturer = "Veronikha, S.Kom, M.Kom.",
          Day = "Wednesday",
          Start = "08:00",
          End = "10:00",
          Place = "Gedung A Ruangan 0210"
        },
      new Course
        {
          CourseName = "Sistem Digital",
          Lecturer = "Setyorini, S.Kom, M.Kom",
          Day = "Saturday",
          Start = "08:00",
          End = "10:00",
          Place = "TULT 0810"
        }
    };
  }
}