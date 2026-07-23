using System;

namespace TmsApi.Domain.Entities;

public class Certificate
{
    public int Id { get; set; } // (Surrogate Primary Key)
    public required string SerialNumber { get; set; } // (Natural Key)
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow; // 

    // 🔗 (Foreign Key + Navigation Property)
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    // 🔗 (Foreign Key + Navigation Property)
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}