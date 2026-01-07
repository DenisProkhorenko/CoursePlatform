using System.ComponentModel.DataAnnotations;

namespace CoursePlatform.Models;

public class Person
{
    public Guid Id { get; set; }
    
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 40 characters")]
    [RegularExpression(@"^[a-zA-Z\s,.'-]+$", ErrorMessage = "Name can not contain digits.")]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Bio must be between 2 and 100 characters")]
    public string? Bio { get; set; }
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "Email must be between 2 and 40 characters")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(student|author)$", ErrorMessage = "Role must be student or author")]
    public string Role { get; set; }

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    public List<Course>? CreatedCourses { get; set; }
    public List<Enrollment>? Enrollments { get; set; }
}