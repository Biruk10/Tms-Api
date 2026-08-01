using MediatR;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Queries;

public class GetStudentScheduleHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<GetStudentScheduleQuery, StudentScheduleDto>
{
    public async Task<StudentScheduleDto> Handle(
        GetStudentScheduleQuery query, CancellationToken ct)
    {
        var enrollments = await enrollmentService.GetByStudentIdAsync(query.StudentId, ct);

        var courses = enrollments.Select(e => new EnrolledCourseDto(
            e.Course.Code,
            e.Course.Title,
            e.EnrolledAt
        )).ToList();

        return new StudentScheduleDto(query.StudentId, courses);
    }
}