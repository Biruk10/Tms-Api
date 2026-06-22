namespace TmsApi.Entities;

public class Student
{
    public int Id { get; set; } // ዋና መታወቂያ (Surrogate Primary Key)
    public required string RegistrationNumber { get; set; } // የተማሪ መለያ ቁጥር
    public required string Name { get; set; }
    public decimal GPA { get; set; }
    public bool IsActive { get; set; } = true;

    // ከኢንሮልመንት ጋር የሚያገናኘው (Navigation Property)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}