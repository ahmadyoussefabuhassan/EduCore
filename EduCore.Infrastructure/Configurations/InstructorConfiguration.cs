using EduCore.Domain.Instructors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            // Name Table 
            builder.ToTable("Instructors");
            // Key
            builder.HasKey(x => x.Id);
            // Properties
            builder.Property(instructor => instructor.Specialization)
                .HasMaxLength(50)
                .HasConversion(specialization => specialization.Value , value => new Specialization(value))
                .IsRequired();
            // Relationships
            builder.HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Instructor>(instructor => instructor.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
