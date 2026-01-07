using CoursePlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoursePlatform.Data;

public static class DbInitializer
{
    public class Reg { public string Password { get; set; } = string.Empty; }

    public static void FillDatabase(CoursePlatformDbContext context)
    {
        // Ensure database exists
        context.Database.EnsureCreated();

        // Check if data already exists to avoid duplication
        if (context.People.Any()) return;

        var hasher = new PasswordHasher<Reg>();
        var dummyReg = new Reg { Password = "Password123!" };

        // 1. Generate 10 People (mix of students and authors)
        var people = new List<Person>();
        for (int i = 1; i <= 10; i++)
        {
            var person = new Person
            {
                Id = Guid.NewGuid(),
                Name = $"User {i}",
                Bio = $"This is a short bio for user number {i}.",
                Email = $"user{i}@example.com",
                Role = i <= 5 ? "author" : "student",
                PasswordHash = hasher.HashPassword(dummyReg, dummyReg.Password)
            };
            people.Add(person);
        }
        context.People.AddRange(people);
        context.SaveChanges();

        // 2. Generate 10 Courses
        var authors = people.Where(p => p.Role == "author").ToList();
        var courses = new List<Course>();
        for (int i = 1; i <= 10; i++)
        {
            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = $"Course Title {i}",
                Description = $"Description for course {i} which is long enough.",
                NumberOfHours = 10 + (i * 5), // Range 10-120
                AuthorId = authors[i % authors.Count].Id
            };
            courses.Add(course);
        }
        context.Courses.AddRange(courses);
        context.SaveChanges();

        // 3. Generate 10 Lessons
        var lessons = new List<Lesson>();
        for (int i = 1; i <= 10; i++)
        {
            lessons.Add(new Lesson
            {
                Id = Guid.NewGuid(),
                Title = $"Lesson {i} Intro",
                Content = $"This is the detailed content for lesson {i} regarding the topic.",
                DurationMinutes = 15 + (i * 10), // Range 1-300
                CourseId = courses[i % courses.Count].Id
            });
        }
        context.Lessons.AddRange(lessons);
        context.SaveChanges();

        // 4. Generate 10 Enrollments
        var students = people.Where(p => p.Role == "student").ToList();
        var enrollments = new List<Enrollment>();
        for (int i = 0; i < 10; i++)
        {
            // Simple logic to link students to courses without violating PK (StudentId, CourseId)
            var student = students[i % students.Count];
            var course = courses[i % courses.Count];

            // Ensure we don't add the exact same composite key twice
            if (!enrollments.Any(e => e.StudentId == student.Id && e.CourseId == course.Id))
            {
                enrollments.Add(new Enrollment
                {
                    StudentId = student.Id,
                    CourseId = course.Id,
                    EnrollmentDate = DateTime.Now.AddDays(-i),
                    Grade = 70 + i // Range 1-100
                });
            }
        }
        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
    }
}