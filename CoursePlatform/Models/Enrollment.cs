using System.ComponentModel.DataAnnotations;

namespace CoursePlatform.Models;

public class Enrollment
{
        [Required(ErrorMessage = "Student ID is required.")]
        public Guid StudentId { get; set; }
        
        public Person Student { get; set; }

        [Required(ErrorMessage = "Course ID is required.")]
        public Guid CourseId { get; set; }
        public Course Course { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }
        
        
        [Range(1, 100, ErrorMessage = "Grade must be between 1 and 100.")]
        public int? Grade { get; set; } 
}