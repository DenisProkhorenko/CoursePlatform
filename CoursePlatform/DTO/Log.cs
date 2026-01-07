using System.ComponentModel.DataAnnotations;
using CoursePlatform.Models;

namespace CoursePlatform.DTO;

public class Log
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(student|author)$", ErrorMessage = "Role must be student or author")]
    public string Role { get; set; }
    
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } =  string.Empty;
}