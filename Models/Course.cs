using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectModelViewController.Models;

public class Course
{
    [Key]
    public int Id { get; init; }
    [Required]
    [MaxLength(60)]
    public required string CourseTitle { get; set; }
    [Required]
    [MaxLength(25)]
    public required string CourseSemester { get; set; }

    public int? ProfessorsAfm { get; set; }
    [ForeignKey("ProfessorsAfm")]
    public virtual Professor? Professor { get; set; }
}