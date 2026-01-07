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

namespace CoursePlatform.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly CoursePlatformDbContext _context;

        public LessonController(CoursePlatformDbContext context)
        {
            _context = context;
        }

        // GET: api/Lesson
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LessonResponse>>> GetLessons()
        {
            var response = await _context.Lessons.Select(l => new LessonResponse()
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                DurationMinutes = l.DurationMinutes,
                CourseId = l.CourseId,
            
            }).ToListAsync();
            
            return response;
        }

        // GET: api/Lesson/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LessonResponse>> GetLesson(Guid id)
        {
            var lesson = await _context.Lessons.FindAsync(id);

            if (lesson == null)
            {
                return NotFound();
            }
            var lessonResponse = new LessonResponse()
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Content = lesson.Content,
                DurationMinutes = lesson.DurationMinutes,
                CourseId = lesson.CourseId,
            };
            return lessonResponse;
        }

        // PUT: api/Lesson/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLesson(Guid id, LessonResponse lesson)
        {
            if (id != lesson.Id)
            {
                return BadRequest();
            }

            var existingLesson = await _context.Lessons.FindAsync(id);
            if (existingLesson == null) return NotFound();
            
            existingLesson.Title = lesson.Title;
            existingLesson.Content = lesson.Content;
            existingLesson.DurationMinutes = lesson.DurationMinutes;
            existingLesson.CourseId = lesson.CourseId;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Lesson
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Lesson>> PostLesson(LessonCreate lesson)
        {
            
            var authorToAdd = _context.Lessons.FirstOrDefault(l => l.Title == lesson.Title);
            if (authorToAdd != null)
                BadRequest();
            
            
            var newLesson = new Lesson()
            {
                Title = lesson.Title,
                Content = lesson.Content,
                DurationMinutes = lesson.DurationMinutes,
                CourseId = lesson.CourseId
                
            };
            
            _context.Lessons.Add(newLesson);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLesson", new { id = newLesson.Id }, lesson);
        }

        // DELETE: api/Lesson/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null)
            {
                return NotFound();
            }

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LessonExists(Guid id)
        {
            return _context.Lessons.Any(e => e.Id == id);
        }
    }
}
