using System;

namespace TmsApi.Entities;

public class Certificate
{
    public int Id { get; set; } // ዋና መታወቂያ (Surrogate Primary Key)
    public required string SerialNumber { get; set; } // የምስክር ወረቀቱ መለያ ቁጥር (Natural Key)
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow; // የተሰጠበት ቀን

    // 🔗 ከተማሪው ጋር የሚያገናኘው (Foreign Key + Navigation Property)
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    // 🔗 ከኮርሱ ጋር የሚያገናኘው (Foreign Key + Navigation Property)
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}