namespace CoursePlatform.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Lesson
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 20 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Content must be between 3 and 500 characters.")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 300, ErrorMessage = "Duration must be between 1 and 300 minutes.")]
    public int? DurationMinutes { get; set; }

    [Required(ErrorMessage = "Course Id is required.")]
    public Guid? CourseId { get; set; }
    
    public Course? Course { get; set; }
}