using EduCore.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduCore.Infrastructure.Configurations
{
    internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);

            // CategoryName Value Object Conversion
            builder.Property(c => c.Name)
                .HasMaxLength(50)
                .HasConversion(name => name.Value, value => new CategoryName(value))
                .IsRequired();

            // Index لضمان عدم تكرار اسم القسم
            builder.HasIndex(c => c.Name)
                .IsUnique();


        }
    }
}