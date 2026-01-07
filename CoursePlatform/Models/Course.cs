using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace CoursePlatform.Models;

public class Course
{   
    [Key]
    public Guid Id { get; set; }
    
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 30 characters")]
    public string Title { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 60 characters")]
    public string Description { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Number Of Hourse is required.")]
    [Range(10, 120, ErrorMessage = "Number of Hourse must be between 10 and 120 characters")]
    public int NumberOfHours { get; set; }
    
    [Required(ErrorMessage = "Author ID is required.")]
    public Guid AuthorId {get; set;}
    
    public Person? Author { get; set; }
    
    public List<Lesson>? Lessons { get; set; }
    
    public List<Enrollment>? Enrollments { get; set; }
}