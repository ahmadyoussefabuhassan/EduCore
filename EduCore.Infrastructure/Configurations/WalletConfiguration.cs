using EduCore.Domain.Shared;
using EduCore.Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            // Table name
            builder.ToTable("Wallets");
            // Key
            builder.HasKey(wallet => wallet.Id);
            // Properties
            builder.OwnsOne(wallet => wallet.Balance, balance =>
            {
                balance.Property(money => money.Amount)
                    .HasColumnName("Balance_Amount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                balance.Property(money => money.Currency)
                    .HasColumnName("Balance_Currency")
                    .HasMaxLength(10)
                    .HasConversion(currency => currency.Code, val => Currency.FromCode(val))
                    .IsRequired();
            });

            builder.Property(wallet => wallet.IsActive)
                .IsRequired();
            builder.Property(wallet => wallet.UpdatedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(wallet => wallet.User)
                .WithOne(user => user.Wallet)
                .HasForeignKey<Wallet>(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
