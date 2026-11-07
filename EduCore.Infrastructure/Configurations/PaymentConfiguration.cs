using EduCore.Domain.Payments;
using EduCore.Domain.Payments.PaymentMethods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(p => p.Id);

            // Money Value Object
            builder.OwnsOne(p => p.Amount, amount =>
            {
                amount.Property(m => m.Amount)
                    .HasColumnName("Amount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                amount.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(10)
                    .HasConversion(c => c.Code, val => EduCore.Domain.Shared.Currency.FromCode(val))
                    .IsRequired();
            });

            // PaymentMethod Smart Enum Conversion (تخزين اسم الطريقة كنص)
            builder.Property(p => p.PaymentMethod)
                .HasMaxLength(50)
                .HasConversion(
                    method => method.Method,
                    value => PaymentMethodFactory.Create(value)
                )
                .IsRequired();

            builder.Property(p => p.AttachmentUrl)
                .HasMaxLength(500)
                .HasConversion(att => att != null ? att.Value : null, v => v != null ? new TransactionAttachmentUrl(v) : null)
                .IsRequired(false);

            builder.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(p => p.PaymentDate).IsRequired();
            builder.Property(p => p.ConfirmedById).IsRequired(false);
            builder.Property(p => p.UpdatedAt).IsRequired(false);

            // Relationships
            builder.HasOne(p => p.Enrollment)
                .WithMany(e => e.Payments)
                .HasForeignKey(p => p.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}