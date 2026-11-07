using EduCore.Domain.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .HasMaxLength(30)
                .HasConversion(n => n.Value, v => new CourseName(v))
                .IsRequired();

            builder.Property(c => c.Description)
                .HasMaxLength(255)
                .HasConversion(d => d.Value, v => new Description(v))
                .IsRequired();

            builder.Property(c => c.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.TotalHours)
                .HasConversion(th => th.Value, v => new TotalHours(v))
                .IsRequired();

            builder.Property(c => c.MaximumStudents)
                .HasConversion(ms => ms.Value, v => new MaximumStudents(v))
                .IsRequired();

            // Price Value Object (Money)
            builder.OwnsOne(c => c.Price, price =>
            {
                price.Property(m => m.Amount)
                    .HasColumnName("Price")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                price.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(10)
                    .HasConversion(c => c.Code, val => EduCore.Domain.Shared.Currency.FromCode(val))
                    .IsRequired();
            });

            // DateRange Value Object (Owned Type)
            builder.OwnsOne(c => c.DateRange, date =>
            {
                date.Property(dr => dr.StartDate).HasColumnName("StartDate");
                date.Property(dr => dr.EndDate).HasColumnName("EndDate");
            });

            // Relationships
            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Instructor)
                .WithMany()
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}