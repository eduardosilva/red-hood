using RedHood.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RedHood.Infrastructure.Databases.Configurations;

public class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Table
        builder.ToTable("products");

        //Keys
        builder.HasKey(s => s.Id);

        // Properties
        builder.Property(s => s.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasMaxLength(250);

        // Relations

        // Indexes
        builder.HasIndex(_ => _.Title).IsUnique();
    }
}