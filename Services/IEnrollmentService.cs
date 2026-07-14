using TmsApi.Dtos;

namespace TmsApi.Services;

public interface IEnrollmentService
{
    // 🎯 The old string id is gone and these 2 should be it.
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct);
    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);
    Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct);
}