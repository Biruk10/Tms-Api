namespace TmsApi.Domain.Entities;

public class Student
{
    public int Id { get; set; } // (Surrogate Primary Key)
    public required string RegistrationNumber { get; set; } // student unique identifier number
    public required string Name { get; set; }
    public decimal GPA { get; set; }
    public bool IsActive { get; set; } = true;

    // connect with Enrollment(Navigation Property)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public bool IsDeleted { get; set; } = false; // For soft delete functionality
    public uint Version { get; set; } = 1; // For optimistic concurrency control
}