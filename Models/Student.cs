using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectModelViewController.Models;

public class Student
{
    [Key]
    [Required]
    public int RegistrationNumber { get; set; }
    [Required]
    [MaxLength(45)]
    public required string Name { get; set; }
    [Required]
    [MaxLength(45)]
    public required string Surname { get; set; }
    [Required]
    [MaxLength(45)]
    public required string Department { get; set; }
    
    [MaxLength(45)]
    public required string UsersUsername { get; set; }
    [ForeignKey("UsersUsername")]
    public virtual User? User { get; set; }
}