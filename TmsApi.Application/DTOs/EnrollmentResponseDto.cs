namespace TmsApi.Application.DTOs;
public record EnrollmentResponseDto(
    int Id,
    int CourseId,
    int StudentId,
    string CourseName,
    string StudentName,
    DateTime EnrolledAt,
    string Status
);