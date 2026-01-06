using System.ComponentModel.DataAnnotations;

namespace ProjectModelViewController.Models;

public class User
{
    [Key]
    [Required]
    [MaxLength(45)]
    public required string Username { get; set; } 
    [Required]
    [MaxLength(100)]
    public required string Password { get; set; } 
    [Required]
    [MaxLength(45)]
    public required string Role { get; set; }    
}