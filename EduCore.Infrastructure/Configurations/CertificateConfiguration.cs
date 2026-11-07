using EduCore.Domain.Certificates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.ToTable("Certificates");
            builder.HasKey(c => c.Id);

            // CertificateNumber Value Object Conversion
            builder.Property(c => c.CertificateNumber)
                .HasMaxLength(50)
                .HasConversion(num => num.Value, value => CertificateNumber.Generate())
                .IsRequired();

            builder.HasIndex(c => c.CertificateNumber)
                .IsUnique();

            builder.Property(c => c.IssueDate)
                .IsRequired();

            // CertificateUrl Value Object Conversion
            builder.Property(c => c.CertificateUrl)
                .HasMaxLength(500)
                .HasConversion(url => url.Value, value => new CertificateUrl(value))
                .IsRequired();

            // Relationships
            builder.HasOne(c => c.Enrollment)
                .WithOne(e => e.Certificate)
                .HasForeignKey<Certificate>(c => c.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}