// --- The contract ---
public interface IEnrollmentService
{
    Task<EnrollmentRecord> EnrollAsync(string studentId, string courseCode);
    Task<EnrollmentRecord?> GetByIdAsync(string id);
    Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync();
    Task<bool> DeleteAsync(string id);
}

// --- The in-memory implementation ---
public class EnrollmentService : IEnrollmentService
{
    private readonly Dictionary<string, EnrollmentRecord> _store = new();
    private readonly ILogger<EnrollmentService> _logger;

    public EnrollmentService(ILogger<EnrollmentService> logger)
    {
        _logger = logger;
    }

    public Task<EnrollmentRecord> EnrollAsync(string studentId, string courseCode)
    {
        // 1. check if the student is already enrolled in the course
        var existing = _store.Values.FirstOrDefault(r => r.StudentId == studentId && r.CourseCode == courseCode);
        if (existing is not null)
        {
            _logger.LogWarning(
                "Duplicate enrollment attempt. {StudentId} already in {CourseCode} record {EnrollmentId}", 
                studentId, courseCode, existing.Id);
            return Task.FromResult(existing);
        }

        //2. is not available in the store, so we create a new enrollment record

        var id = Guid.NewGuid().ToString("N")[..8];
        var record = new EnrollmentRecord(id, studentId, courseCode, DateTime.UtcNow);
        _store[id] = record;
        
        //Information log for successful enrollment
        _logger.LogInformation(
            "Enrolled {StudentId} in {CourseCode} record {EnrollmentId}", 
            studentId, courseCode, id);
            
        return Task.FromResult(record);
    }

    public Task<EnrollmentRecord?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var record);

        if (record is null)
        {
            // if the record is not found, log a warning message
            _logger.LogWarning("Enrollment record {EnrollmentId} not found", id);
        }
        
        return Task.FromResult(record);
    }

    public Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync()
    {
        IReadOnlyList<EnrollmentRecord> all = _store.Values.ToList();
        return Task.FromResult(all);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);
        if (removed)
        {
            // if the record is successfully removed, log an information message
            _logger.LogInformation("Enrollment record {EnrollmentId} deleted", id);
        }
        else
        {
            // if the record is not found, log a warning message
            _logger.LogWarning("Enrollment record {EnrollmentId} not found for deletion", id);
        }
        return Task.FromResult(removed);
    }
}

// --- The data shape ---
public record EnrollmentRecord(
    string Id,
    string StudentId,
    string CourseCode,
    DateTime EnrolledAt);