using EduCore.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable("Sessions");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                .HasMaxLength(30)
                .HasConversion(t => t.Value, v => new Title(v))
                .IsRequired();

            builder.Property(s => s.Description)
                .HasMaxLength(255)
                .HasConversion(d => d.Value, v => new Description(v))
                .IsRequired();

            // TimeRange Value Object
            builder.OwnsOne(s => s.TimeRange, time =>
            {
                time.Property(tr => tr.StartTime).HasColumnName("StartTime").IsRequired();
                time.Property(tr => tr.EndTime).HasColumnName("EndTime").IsRequired();
            });

            builder.Property(s => s.Date).IsRequired();

            // Relationships
            builder.HasOne(s => s.Course)
                .WithMany(c => c.Sessions)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}