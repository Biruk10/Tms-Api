namespace TmsApi.Domain.Entities;

public class Assessment
{
    public int Id { get; set; } // (Surrogate Primary Key)
    public required string Title { get; set; } // Midterm, Final Quiz)
    public decimal MaxScore { get; set; } // 
    public decimal Weight { get; set; } // 

    // 🔗 (Foreign Key + Navigation Property)
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}