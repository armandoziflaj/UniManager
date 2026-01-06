using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectModelViewController.Models;

public class CourseHasStudent
{
    public required int CourseId { get; set; }
    [ForeignKey("CourseId")]
    public virtual Course? Course { get; set; }

    public required int StudentsRegistrationNumber { get; set; }
    [ForeignKey("StudentsRegistrationNumber")]
    public virtual Student? Student { get; set; }

    public int? GradeCourseStudent { get; set; }
}