using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppCleanArch.Domain.Entities;

public class Enrollment
{
  [Key]
  public int Id { get; set; }

  [Required]
  public int StudentId { get; set; }

  [Required]
  public int CourseId { get; set; }

  // Navigation Properties
  public Student Student { get; set; }
  public Course Course { get; set; }
}
