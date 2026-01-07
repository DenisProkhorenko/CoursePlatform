using System.ComponentModel.DataAnnotations;
using CoursePlatform.Models;

namespace CoursePlatform.DTO;

public class Reg
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(40, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(student|author)$", ErrorMessage = "Role must be student or author")]
    public string Role { get; set; }
    
    public string Password { get; set; }
}