using System.Reflection.Metadata;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Seeds;

public static class StudentSeed
{
  public static List<Student> Students()
  {
    List<Student> students = new List<Student>();

    return new List<Student>
    {
    new Student { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 20 },
    new Student { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 22 },
    new Student { Id = 3, Name = "Charlie", Email = "charlie@example.com", Age = 21 }
    };
  }
}