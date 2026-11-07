using EduCore.Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // Table name
            builder.ToTable("Roles");
            // Primary key
            builder.HasKey(role => role.Id);
            // Properties
            builder.Property(role => role.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasConversion(n => n.Value, valu => new Name(valu));
            builder.Ignore(role =>  role.DisplayName);
            builder.Property(role => role.IsSystemRole)
                .IsRequired();
        }
    }
}
