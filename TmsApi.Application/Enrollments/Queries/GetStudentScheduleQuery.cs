using MediatR;

namespace TmsApi.Application.Enrollments.Queries;

public record GetStudentScheduleQuery(int StudentId) : IRequest<StudentScheduleDto>;

public record StudentScheduleDto(int StudentId, List<EnrolledCourseDto> Courses);

public record EnrolledCourseDto(string CourseCode, string CourseTitle, DateTime EnrolledAt);