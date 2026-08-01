using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Common;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Enrollments.Queries;

namespace TmsApi.Api.Controllers.V2;

[ApiController]
[Route("api/v{version:apiVersion}/enrollments")]
[ApiVersion("2.0")]
public class EnrollmentsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> EnrollStudent(
        [FromBody] EnrollStudentCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);

        return result.Match<IActionResult>(
            success => Created($"/api/v2/enrollments/{success.StudentId}/schedule", success),
            failure => MapErrorToProblemDetails(failure)
        );
    }

    [HttpGet("{studentId:int}/schedule")]
    public async Task<IActionResult> GetStudentSchedule(
        int studentId,
        CancellationToken ct)
    {
        var schedule = await mediator.Send(new GetStudentScheduleQuery(studentId), ct);
        return Ok(schedule);
    }

    private IActionResult MapErrorToProblemDetails(EnrollmentError error)
    {
        var statusCode = error.Code switch
        {
            "course_not_found" => StatusCodes.Status404NotFound,
            "course_full" => StatusCodes.Status409Conflict,
            "already_enrolled" => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message,
            type: $"https://tms.example.com/errors/{error.Code}"
        );
    }
}