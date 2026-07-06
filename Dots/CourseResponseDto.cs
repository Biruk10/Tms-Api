namespace TmsApi.Dtos;

public record CourseResponseDto(
    int Id,
    string Code,
    string Title,
    int MaxCapacity,
    int EnrollmentCount); // We only keep the number to avoid navigation property leaks.