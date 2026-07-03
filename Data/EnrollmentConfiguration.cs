using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;

namespace TmsApi.Data;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Grade).HasPrecision(3, 2);

        // 🔗 Relationships (የተማሪ እና የኮርስ ግንኙነት ከነ DeleteBehavior ህግ ጋር)
        builder.HasOne(e => e.Student)
               .WithMany(s => s.Enrollments)
               .HasForeignKey(e => e.StudentId)
               .OnDelete(DeleteBehavior.Cascade); // ተማሪው ከጠፋ ምዝገባው ይጥፋ

        builder.HasOne(e => e.Course)
               .WithMany(c => c.Enrollments)
               .HasForeignKey(e => e.CourseId)
               .OnDelete(DeleteBehavior.Restrict); // 🛡️ ኮርስ ከተመዘገበበት በኋላ እንዳይጠፋ ይከለክላል!
    }
}