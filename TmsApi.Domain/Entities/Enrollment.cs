using System;

namespace TmsApi.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; } // Foreign Key pointing to Student
    public int CourseId { get; set; }  // Foreign Key pointing to Course
    public decimal? Grade { get; set; } 
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Pending";

    // 
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public bool IsArchived { get; set; } = false;
}