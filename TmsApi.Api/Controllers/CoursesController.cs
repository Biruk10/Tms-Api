using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService, LinkGenerator linkGenerator) : ControllerBase
{

    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by ID")]
    [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
public async Task<IActionResult> GetCourseById(int id, CancellationToken ct) // 🎯 The method name should be GetCourseById.
{
    var course = await courseService.GetByIdAsync(id, ct);
    if (course == null)
    {
        return NotFound();
    }
    // 1.Generating HATEOAS links with LinkGenerator
    var selfHref = linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id });
    
    // Since the enrollments list is in another controller (EnrollmentsController), we will generate it with GetPathByAction.
    var enrollmentsHref = linkGenerator.GetPathByAction(
        HttpContext, 
        action: "GetEnrollments", 
        controller: "Enrollments", 
        values: new { courseId = id }
    );

    // 2. Building a list of links (List<LinkDto>)
    var links = new List<LinkDto>
    {
        new(selfHref ?? "", "self", "GET"),
        new(selfHref ?? "", "update", "PUT"),
        new(selfHref ?? "", "delete", "DELETE"),
        new(enrollmentsHref ?? "", "enrollments", "GET")
    };

    // 🎯 Conditional Link: An enrollment link is added only if the course is not full.
    if (course.EnrollmentCount < course.MaxCapacity)
    {
        links.Add(new LinkDto(enrollmentsHref ?? "", "enroll", "POST"));
    }

    // 3. Constructing and returning CourseDetailDto
    var detailDto = new CourseDetailDto
    {
        Id = course.Id,
        Code = course.Code,
        Title = course.Title,
        MaxCapacity = course.MaxCapacity,
        EnrollmentCount = course.EnrollmentCount,
        Links = links
    };
    return Ok(detailDto);
}
   
[HttpGet]
[ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
[EndpointSummary("List courses with pagination")]
[EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
{
    // 🎯 Since the service itself returns a PagedResponse, we accept it directly and send it in Ok().
    var response = await courseService.GetCoursesAsync(request, ct);
    return Ok(response);
}
    [HttpPost]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Create a new course")]
    [EndpointDescription("Creates a course with a unique code. Returns 409 if the course code already exists.")]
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