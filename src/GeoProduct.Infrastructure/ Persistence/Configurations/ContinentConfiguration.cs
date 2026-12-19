using GeoProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoProduct.Infrastructure.Persistence.Configurations;

//ارتباط ها در قاره
public class ContinentConfiguration : IEntityTypeConfiguration<Continent>
{
    public void Configure(EntityTypeBuilder<Continent> builder)
    {
        builder.ToTable("Continents");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        // قانون: Code یکتا باشد
        builder.HasIndex(c => c.Code)
            .IsUnique();

        // رابطه یک به چند: Continent -> Countries
        builder.HasMany(c => c.Countries)
            .WithOne(country => country.Continent)
            .HasForeignKey(country => country.ContinentId)
            .OnDelete(DeleteBehavior.Restrict); // قانون: قاره‌ای که کشور دارد قابل حذف نباشد
    }
}