using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AspNetMvcMonolithic.Models.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
             builder.ToTable(nameof(Product));
             builder.HasQueryFilter(e => !e.IsDeleted);
             builder.HasKey(e => e.Id);
             builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
             builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
             builder.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
             builder.Property(e => e.IsDeleted)
                             .HasDefaultValue(false);
        }
    }
}
