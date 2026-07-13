using Microsoft.AspNetCore.Mvc;
using TmsApi.Dtos;
using TmsApi.Services;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetCourseById))] // 🎯 Make sure Name is present here and the name is correct.
public async Task<IActionResult> GetCourseById(int id, CancellationToken ct) // 🎯 The method name should be GetCourseById.
{
    var course = await courseService.GetByIdAsync(id, ct);
    if (course == null)
    {
        return NotFound();
    }
    return Ok(course);
}
   
    [HttpGet]
public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
{
    var result = await courseService.GetCoursesAsync(request, ct);
    return Ok(result);
}

    [HttpPost]
public async Task<IActionResult> CreateCourse(CreateCourseRequest request, CancellationToken ct)
{
    // 🎯 Business Rule 1: Returns 409 Conflict if the code already exists.
    if (await courseService.CodeExistsAsync(request.Code, ct))
    {
        return Conflict(new ProblemDetails
        {
            Title = "Course code already exists",
            Detail = $"A course with code '{request.Code}' is already registered.",
            Status = StatusCodes.Status409Conflict
        });
    }

    var result = await courseService.CreateAsync(request, ct);
    return CreatedAtAction(nameof(GetCourseById), new { id = result.Id }, result);
}
}