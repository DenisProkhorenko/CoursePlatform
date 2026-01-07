using System.ComponentModel.DataAnnotations;

namespace CoursePlatform.DTO;

public class EnrollmentCreate
{
    [Required(ErrorMessage = "Student ID is required.")]
    public Guid StudentId { get; set; }
    
    
    [Required(ErrorMessage = "Course ID is required.")]
    public Guid CourseId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EnrollmentDate { get; set; }
    
    [Range(1, 100, ErrorMessage = "Grade must be between 1 and 100.")]
    public int? Grade { get; set; } 
}