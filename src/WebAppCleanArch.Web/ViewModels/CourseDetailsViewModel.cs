using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.ViewModels
{
  public class CourseDetailsViewModel
  {
    public Course Course { get; set; }
    public List<Student> Students { get; set; }
  }
}
