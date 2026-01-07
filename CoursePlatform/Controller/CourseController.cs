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
using Microsoft.AspNetCore.Cors;

namespace CoursePlatform.Controller
{
    [Route("api/[controller]")]
    [EnableCors("VueDevPolicy")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CoursePlatformDbContext _context;

        public CourseController(CoursePlatformDbContext context)
        {
            _context = context;
        }

        // GET: api/Course
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseResponse>>> GetCourses()
        {
            var response = await _context.Courses.Select(c => new CourseResponse()
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    NumberOfHours = c.NumberOfHours,
                    AuthorId = c.AuthorId,

                }).ToListAsync();
            return response;
        }
        
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CourseResponse>>> GetCoursesByTitle([FromQuery] string title)
        {
            var response =  new List<CourseResponse>();
            if (string.IsNullOrEmpty(title)) return BadRequest();
            
            IQueryable<Course> query = _context.Courses;
            var filteredCourses =   await query.Where(c => c.Title.Contains(title)).ToListAsync();
            
            if (filteredCourses.Count == 0) return BadRequest("No Courses was found by your request");
            
            foreach (var course in filteredCourses)
            {
                response.Add(new CourseResponse()
                {
                    Id = course.Id,
                    Title = course.Title,
                    Description = course.Description,
                    NumberOfHours = course.NumberOfHours,
                    AuthorId = course.AuthorId,
                });
            }
            return response;
            
        }

        // GET: api/Course/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseResponse>> GetCourse(Guid id)
        {
            IQueryable<Course> query =  _context.Courses.Include(c => c.Author).Include(c => c.Lessons).AsQueryable();
            var course = await query.Where(c => c.Id == id).ToListAsync();
            
            
            if (course.Count == 0)
            {
                return NotFound();
            }

            var lessonsResp = new List<LessonResponse>(); 
            foreach (var lesson in course[0].Lessons)
            {
                lessonsResp.Add(new LessonResponse()
                {
                    Id = lesson.Id,
                    Title = lesson.Title,
                    Content = lesson.Content,
                    DurationMinutes = lesson.DurationMinutes,
                    CourseId = lesson.CourseId,
                });
            }
            var courseResponse = new CourseResponse()
            {
                Id = course[0].Id,
                Title = course[0].Title,
                Description = course[0].Description,
                NumberOfHours = course[0].NumberOfHours,
                AuthorId = course[0].AuthorId,
                Lessons = lessonsResp,
            };

            return courseResponse;
        }

        // PUT: api/Course/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(Guid id, CourseResponse course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }

           
            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null) return NotFound();
            
            existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.NumberOfHours = course.NumberOfHours;
            existingCourse.AuthorId = course.AuthorId;
            
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Course
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CourseResponse>> PostCourse(CourseCreate course)
        {
            var newCourse = new Course()
            {
                Title = course.Title,
                Description = course.Description,
                NumberOfHours = course.NumberOfHours,
                AuthorId = course.AuthorId,
                
            };
            
            _context.Courses.Add(newCourse);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCourse", new { id = newCourse.Id }, course);
        }

        // DELETE: api/Course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CourseExists(Guid id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}
