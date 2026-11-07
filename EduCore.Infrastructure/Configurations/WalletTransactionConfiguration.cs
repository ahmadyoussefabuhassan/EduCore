using EduCore.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class WalletTransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");
            builder.HasKey(transaction => transaction.Id);

            builder.OwnsOne(transaction => transaction.Amount, amount =>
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

            builder.Property(transaction => transaction.Description)
                .HasMaxLength(255)
                .HasConversion(d => d != null ? d.Value : null, v => v != null ? new Description(v) : null)
                .IsRequired(false);

            builder.Property(transaction => transaction.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(transaction => transaction.CreatedAt).IsRequired();

            // Relationships
            builder.HasOne(transaction => transaction.Wallet)
                .WithMany() 
                .HasForeignKey(transaction => transaction.WalletId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(transaction => transaction.User)
                .WithMany()
                .HasForeignKey(transaction => transaction.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
