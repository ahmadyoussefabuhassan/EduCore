using EduCore.Domain.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Name Table
            builder.ToTable("Students");
            // Key
            builder.HasKey(x => x.Id);
            // Properties
            builder.Property(student => student.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(10);
            builder.Property(student => student.RegistrationDate)
                .IsRequired();
            // Relationships
            builder.HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Student>(student => student.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
