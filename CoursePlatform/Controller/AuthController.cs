using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CoursePlatform.Data;
using CoursePlatform.DTO;
using CoursePlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace CoursePlatform.Controller;

[Route("api/[controller]")]
[EnableCors("VueDevPolicy")]
[ApiController]

public class AuthController :  ControllerBase
{
    private readonly CoursePlatformDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration,CoursePlatformDbContext context)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<ActionResult<string>> Register(Reg personRegCreds)
    {
        var pers = _context.People.FirstOrDefault(p=>p.Email.Equals(personRegCreds.Email) && p.Role.Equals(personRegCreds.Role));
        if (pers != null)
        {
            return BadRequest("It looks like you already have an account with email:" + personRegCreds.Email + "\nand role: " + personRegCreds.Role);
        }
        var hashedPassword = new PasswordHasher<Reg>().HashPassword(personRegCreds, personRegCreds.Password);
        
        var person = new Person()
        {
            Name = personRegCreds.Name,
            Email = personRegCreds.Email,
            Role = personRegCreds.Role,
            PasswordHash = hashedPassword
        };
        
        _context.People.Add(person);
        await _context.SaveChangesAsync();

        var logCr = new Log()
        {
            Email = personRegCreds.Email,
            Role = personRegCreds.Role,
            Password = personRegCreds.Password,
        };

        var token = Login(logCr);
        return token;
    }

    [HttpPost("login")]
    public ActionResult<string> Login(Log personLogCreds)
    {
        var pers = _context.People.FirstOrDefault(p => p.Email.Equals(personLogCreds.Email) && p.Role.Equals(personLogCreds.Role));
        if (pers == null)
        {
            return BadRequest("It looks like there is no user with such email:" +  personLogCreds.Email + "\nand role: " + personLogCreds.Role);
        }

        if (new PasswordHasher<Log>().VerifyHashedPassword(personLogCreds, pers.PasswordHash, personLogCreds.Password) ==  PasswordVerificationResult.Failed)
        {
            return BadRequest("Password doesn't match");
        }

        string token = CreateToken(personLogCreds);
        return token;
    }
    
    [HttpPost("StudentAdd")]
    [Authorize(Roles = "student")]
    public async Task<ActionResult<Enrollment>> PostEnrollmentByStudent(EnrollmentCreateByStudent enrollment)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var role = User.FindFirstValue(ClaimTypes.Role);
        var res = _context.People.FirstOrDefault(p => p.Email == email && p.Role == role);
        if (res == null) return Unauthorized();
        var enr = _context.Enrollments.FirstOrDefault(p => p.StudentId == res.Id && p.CourseId == enrollment.CourseId);
        if (enr != null) return BadRequest("You already enrolled");
            
        var newEnrollment = new Enrollment()
        {
            StudentId = res.Id,
            CourseId = enrollment.CourseId,
            EnrollmentDate = enrollment.EnrollmentDate,
            Grade = enrollment.Grade,

        };
            
        _context.Enrollments.Add(newEnrollment);
        await _context.SaveChangesAsync();
            
        return Ok();
    }

    private string CreateToken(Log personLogCreds)
    {
        var claims = new List<Claim>();
        
        claims.Add(new Claim(ClaimTypes.Email, personLogCreds.Email));
        claims.Add(new Claim(ClaimTypes.Role, personLogCreds.Role));
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));
        
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescription = new JwtSecurityToken(
            issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
            audience: _configuration.GetValue<string>("AppSettings:Audience"),
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
            );
        return new JwtSecurityTokenHandler().WriteToken(tokenDescription);
    }
}