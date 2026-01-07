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
    public class PersonController : ControllerBase
    {
        private readonly CoursePlatformDbContext _context;

        public PersonController(CoursePlatformDbContext context)
        {
            _context = context;
        }

        // GET: api/Author
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonResponse>>> GetPeople()
        {
            var response = await _context.People
                .Include(p => p.CreatedCourses) 
                .Select(p => new PersonResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Bio = p.Bio,
                    Email = p.Email,
                    Role = p.Role,
                    CreatedCourses = p.CreatedCourses.Select(c => new CourseResponse
                    {
                        Id = c.Id,
                        Title = c.Title,
                        Description = c.Description,
                        NumberOfHours = c.NumberOfHours,
                        AuthorId = c.AuthorId
                    }).ToList(),
                    
                })
                .ToListAsync();
            
            return response;
        }

        // GET: api/Author/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonResponse>> GetPerson(Guid id)
        {
            var response = await _context.People
                .AsNoTracking() 
                .Where(p => p.Id == id) 
                .Select(p => new PersonResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Bio = p.Bio,
                    Email = p.Email,
                    Role = p.Role,
                    CreatedCourses = p.CreatedCourses.Select(c => new CourseResponse
                    {
                        Id = c.Id,
                        Title = c.Title,
                        Description = c.Description,
                        NumberOfHours = c.NumberOfHours,
                        AuthorId = c.AuthorId
                    }).ToList(),
                    
                }).FirstOrDefaultAsync();
            return response;
        }

        // // PUT: api/Author/5
        // // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        // [HttpPut("{id}")]
        // public async Task<IActionResult> PutAuthor(Guid id, PersonResponse person)
        // {
        //     if (id != person.Id)
        //     {
        //         return BadRequest();
        //     }
        //
        //     var existingAuthor = await _context.Authors.FindAsync(id);
        //     if (existingAuthor == null) return NotFound();
        //     
        //     existingAuthor.Name = person.Name;
        //     existingAuthor.Email = person.Email;
        //     existingAuthor.Bio = person.Bio;
        //     
        //     await _context.SaveChangesAsync();
        //     
        //     return NoContent();
        // }

        // POST: api/Author
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PersonResponse>> PostAuthor(PersonCreate person)
        {
            var authorToAdd = _context.People.FirstOrDefault(a => a.Email == person.Email);
            if (authorToAdd != null)
                BadRequest();

            var newAuthor = new Person()
            {
                Name = person.Name,
                Bio = person.Bio,
                Email = person.Email,
                Role = person.Role,
            };
            
            _context.People.Add(newAuthor);
            await _context.SaveChangesAsync();
    
            return CreatedAtAction("GetPerson", new { id = newAuthor.Id }, person);
        }

        // DELETE: api/Author/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var author = await _context.People.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            _context.People.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AuthorExists(Guid id)
        {
            return _context.People.Any(e => e.Id == id);
        }
    }
}
