using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoursePlatform.Data;
using CoursePlatform.DTO;
using CoursePlatform.Models;
using Microsoft.AspNetCore.Authorization;

namespace CoursePlatform.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly CoursePlatformDbContext _context;

        public EnrollmentController(CoursePlatformDbContext context)
        {
            _context = context;
        }

        // GET: api/Enrollment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnrollmentResponse>>> GetEnrollments()
        {
            var response = await _context.Enrollments.Select(a => new EnrollmentResponse()
            {
                
                StudentId = a.StudentId,
                Student = a.Student,
                CourseId = a.CourseId,
                Course = a.Course,
                EnrollmentDate = a.EnrollmentDate,
                Grade = a.Grade,
            
            }).ToListAsync();
            
            return response;
        }

        // GET: api/Enrollment/5
        [HttpGet("{studentId, courseId}")]
        public async Task<ActionResult<EnrollmentResponse>> GetEnrollment(Guid studentId, Guid courseId)
        {
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

            if (enrollment == null)
            {
                return NotFound();
            }

            var enrollmentResponse = new EnrollmentResponse()
            {

                StudentId = enrollment.StudentId,
                Student = enrollment.Student,
                CourseId = enrollment.CourseId,
                Course = enrollment.Course,
                EnrollmentDate = enrollment.EnrollmentDate,
                Grade = enrollment.Grade,

            };
            return enrollmentResponse;
        }

        // PUT: api/Enrollment/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{studentId, courseId}")]
        public async Task<IActionResult> PutEnrollment(Guid studentId, Guid courseId, EnrollmentResponse enrollment)
        {
            if (studentId != enrollment.StudentId && courseId != enrollment.CourseId)
            {
                return BadRequest();
            }

            var existingEnrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (existingEnrollment == null) return NotFound();

            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.EnrollmentDate = enrollment.EnrollmentDate;
            existingEnrollment.Grade = enrollment.Grade;
            
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // POST: api/Enrollment
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        
        
        [HttpPost]
        public async Task<ActionResult<Enrollment>> PostEnrollment(EnrollmentCreate enrollment)
        {
            var res = await _context.People.FindAsync(enrollment.StudentId);
            if (res == null)
            {
                return(BadRequest());
            }
            if (!EnrollmentExists(res.Id, enrollment.CourseId))
                BadRequest();
            
            var newEnrollment = new Enrollment()
            {
                StudentId = res.Id,
                CourseId = enrollment.CourseId,
                EnrollmentDate = enrollment.EnrollmentDate,
                Grade = enrollment.Grade,

            };
            
            _context.Enrollments.Add(newEnrollment);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction("GetEnrollment", new { studentId = newEnrollment.StudentId, courseId = newEnrollment.CourseId }, enrollment);
        }
        
        // DELETE: api/Enrollment/5
        [HttpDelete("{studentId, courseId}")]
        public async Task<IActionResult> DeleteEnrollment(Guid studentId, Guid courseId)
        {
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (enrollment == null)
            {
                return NotFound();
            }

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EnrollmentExists(Guid StudentId,  Guid CourseId)
        {
            return _context.Enrollments.Any(e => e.StudentId == StudentId && e.CourseId == CourseId);
        }
    }
}
