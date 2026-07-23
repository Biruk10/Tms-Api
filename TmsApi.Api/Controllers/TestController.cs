using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;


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
        var results = orderedQuery.ToList(); // 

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

// 👥 2. (Group Students by Active Status)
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

// 🎓 3.  (Top 3 Students by GPA)
[HttpGet("top-students")]
public IActionResult GetTopStudents()
{
    var topStudents = context.Students
        .OrderByDescending(s => s.GPA)
        .Take(3)
        .ToList();

    return Ok(topStudents);
}

// 🔗 4.  (LINQ Join: Student + Course)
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
//5. Paginated Students 
[HttpGet("Students-paged")]
public IActionResult GetStudentsPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20){
    var pagedStudents = context.Students
        .OrderBy(s => s.Name)
        .Skip((page -1) * pageSize)
        .Take(pageSize)
        .ToList();

        return Ok(pagedStudents);

}
//Top 5 Courses By Enrollment
[HttpGet("top-courses")]
public IActionResult GetTopCourses()
{
    var topCourses = context.Enrollments
        .GroupBy(e => e.CourseId)
        .Select(g => new
        {
            CourseId = g.Key,
            //
            CourseTitle = context.Courses.Where(c => c.Id == g.Key).Select(c => c.Title).FirstOrDefault(),
            EnrollmentCount = g.Count()
        })
        .OrderByDescending(x => x.EnrollmentCount)
        .Take(5)
        .ToList();

    return Ok(topCourses);
}
[HttpGet("n-plus-one-trap")]
public async Task<IActionResult> RunNPlusOne(CancellationToken cancellationToken)
{
    // 1.  (1 Query)
    var students = await context.Students.AsNoTracking().ToListAsync(cancellationToken);
    
    var resultList = new List<string>();

    // 2. (N Queries)
    foreach (var s in students)
    {
        var count = await context.Enrollments
            .AsNoTracking()
            .CountAsync(e => e.StudentId == s.Id, cancellationToken);
            
        resultList.Add($"{s.Name}: {count} enrollments");
    }

    return Ok(resultList);
}
[HttpGet("n-plus-one-fix")]
public async Task<IActionResult> FixNPlusOne(CancellationToken cancellationToken)
{
    // 
    var report = await context.Students
        .AsNoTracking()
        .Select(s => new
        {
            s.Name,
            EnrollmentCount = s.Enrollments.Count // EF Core translates to SQL Subquery
        })
        .ToListAsync(cancellationToken);

    var resultList = report.Select(r => $"{r.Name}: {r.EnrollmentCount} enrollments").ToList();

    return Ok(resultList);
}
[HttpGet("concurrency-test")]
public async Task<IActionResult> TestConcurrency()
{
    // A. Setup: Create a fresh student for this test to avoid 500 errors
    var testStudent = new Student 
    { 
        RegistrationNumber = $"TEST-{Guid.NewGuid().ToString().Substring(0, 8)}",
        Name = "Alice Smith", 
        GPA = 3.5m, 
        IsActive = true 
    };
    context.Students.Add(testStudent);
    await context.SaveChangesAsync();
    
    var generatedId = testStudent.Id;

    // 1. Fetch this student for two different users at the same time
    var studentA = await context.Students.FirstOrDefaultAsync(s => s.Id == generatedId);
    var studentB = await context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == generatedId);

    if (studentA == null || studentB == null) return NotFound("Student not found");

    // 2. User A updates the name and saves first (changes the Version in DB)
    studentA.Name = "Alice Smith - Updated by User A";
    await context.SaveChangesAsync();

    // 3. User B tries to update using the old data (should be blocked!)
    try
    {
        context.Students.Update(studentB);
        studentB.GPA = 3.99m; // User B makes a GPA update
        await context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException ex)
    {
        // 🎯 The exception is caught here! Concurrency protection worked!
        return Ok(new { Message = "🛡️ Concurrency worked correctly! The second user was blocked from overwriting data.", Error = ex.Message });
    }

    return Ok("No conflict detected");
}
[HttpPost("bulk-archive")]
public async Task<IActionResult> BulkArchiveEnrollments(CancellationToken cancellationToken)
{
    // ⚡ Fix everything with just one SQL UPDATE statement using ExecuteUpdateAsync.
    // This code executes directly on SQL without loading (loading) any data from the database!
    int affectedRows = await context.Enrollments
        .Where(e => !e.IsArchived)
        .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsArchived, true), cancellationToken);

    return Ok(new { Message = $"Successfully archived {affectedRows} enrollments in bulk." });
}
[HttpGet("admin-all-students")]
        public async Task<IActionResult> GetAllStudentsForAdmin(CancellationToken cancellationToken)
        {
            var allStudents = await context.Students
                .IgnoreQueryFilters()
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return Ok(allStudents);
        }
}