using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TmsApi.Data;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/test")]
public class TestController(TmsDbContext context) : ControllerBase
{
    [HttpGet("deferred")]
    public IActionResult TestDeferred()
    {
        Console.WriteLine("\n>>> STEP 1: Building the query object (no database contact)...");
        var query = context.Students.Where(s => s.GPA >= 3.0m);

        Console.WriteLine(">>> STEP 2: Appending a sorting clause...");
        var orderedQuery = query.OrderBy(s => s.Name);

        Console.WriteLine(">>> STEP 3: Materializing query into a C# List...");
        var results = orderedQuery.ToList(); // ⚡ እውነተኛው የዳታቤዝ ግንኙነት የሚቀሰቀሰው እዚህ ላይ ብቻ ነው!

        Console.WriteLine(">>> STEP 4: Materialization finished. List populated.\n");
        return Ok(results);
    }
    // 📊 1.(Average GPA of Active Students)
[HttpGet("active-gpa")]
public IActionResult GetActiveGpa()
{
    var averageGpa = context.Students
        .Where(s => s.IsActive)
        .Average(s => s.GPA);

    return Ok(new { AverageGpa = averageGpa });
}

// 👥 2. ተማሪዎችን በሁኔታቸው መመደብ (Group Students by Active Status)
[HttpGet("group-by-status")]
public IActionResult GroupByStatus()
{
    var grouped = context.Students
        .GroupBy(s => s.IsActive)
        .Select(g => new
        {
            Status = g.Key ? "Active" : "Inactive",
            Count = g.Count(),
            Students = g.Select(s => s.Name).ToList()
        })
        .ToList();

    return Ok(grouped);
}

// 🎓 3. ከፍተኛ ውጤት ያላቸው 3 ተማሪዎች (Top 3 Students by GPA)
[HttpGet("top-students")]
public IActionResult GetTopStudents()
{
    var topStudents = context.Students
        .OrderByDescending(s => s.GPA)
        .Take(3)
        .ToList();

    return Ok(topStudents);
}

// 🔗 4. ተማሪዎችን ከነተመዘገቡበት ኮርስ ጋር ማገናኘት (LINQ Join: Student + Course)
[HttpGet("enrollment-details")]
public IActionResult GetEnrollmentDetails()
{
    var details = context.Enrollments
        .Join(
            context.Students,
            enrollment => enrollment.StudentId,
            student => student.Id,
            (enrollment, student) => new { enrollment, student }
        )
        .Join(
            context.Courses,
            combined => combined.enrollment.CourseId,
            course => course.Id,
            (combined, course) => new
            {
                StudentName = combined.student.Name,
                CourseTitle = course.Title,
                Grade = combined.enrollment.Grade
            }
        )
        .ToList();

    return Ok(details);
}
}