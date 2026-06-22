namespace TmsApi.Entities;

public class Assessment
{
    public int Id { get; set; } // ዋና መታወቂያ (Surrogate Primary Key)
    public required string Title { get; set; } // የፈተናው ርዕስ (ለምሳሌ Midterm, Final Quiz)
    public decimal MaxScore { get; set; } // ሊያዝ የሚችለው ከፍተኛ ውጤት (ለምሳሌ 100)
    public decimal Weight { get; set; } // ከጠቅላላው ማርክ ላይ ያለው ድርሻ (ለምሳሌ 0.30m ለ 30%)

    // 🔗 ከባለቤቱ ኮርስ ጋር የሚያገናኘው (Foreign Key + Navigation Property)
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}