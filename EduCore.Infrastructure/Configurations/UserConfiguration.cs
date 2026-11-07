using EduCore.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {   
            // Name Table
            builder.ToTable("Users");
            // Key
            builder.HasKey(user => user.Id);
            // Properties
            builder.Property(user => user.FirstName)
                .HasMaxLength(50)
                .HasConversion(firstname => firstname.Value , value => new FirstName(value))
                .IsRequired();
            builder.Property(user => user.LastName)
                .HasMaxLength(50)
                .HasConversion(lastname => lastname.Value , value => new LastName(value))
                .IsRequired();
            builder.Ignore(user => user.FullName);
            builder.Property(user => user.Email)
                .HasMaxLength(100)
                .HasConversion(email => email.Value , value => new Domain.Users.Email(value))
                .IsRequired();
            builder.Property(user => user.PasswordHash)
                .HasMaxLength(255)
                .HasConversion(passwordhash => passwordhash.Value, value => new PasswordHash(value))
                .IsRequired();
            builder.Property(user => user.PhoneNumber)
               .HasMaxLength(20)
               .HasConversion(phone => phone.Value, value => new PhoneNumber(value))
               .IsRequired();
            builder.Property(user => user.Address)
               .HasMaxLength(255)
               .HasConversion(address => address.Value, value => new Address(value))
               .IsRequired();
            builder.Property(user => user.ImageUrl)
               .HasMaxLength(500)
               .HasConversion(img => img != null ? img.Value : null, v => v != null ? new ImageUrl(v) : null)
               .IsRequired(false);
            builder.Property(user => user.Gender)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
            builder.Property(user => user.CreatedAt)
                .IsRequired();
            // Indexs
            builder.HasIndex(user => user.Email)
                .IsUnique();
            builder.HasIndex(user => user.Id)
                .IsUnique();
            // Relationships
            builder.HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
