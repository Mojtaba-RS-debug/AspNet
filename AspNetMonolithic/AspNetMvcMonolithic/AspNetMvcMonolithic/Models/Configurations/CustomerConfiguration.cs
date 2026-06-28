using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AspNetMvcMonolithic.Models.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
             builder.ToTable(nameof(Customer));
             builder.HasQueryFilter(e => !e.IsDeleted);
             builder.HasKey(e => e.Id);
             builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
             builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
             builder.Property(e => e.NationalCode).IsRequired().HasMaxLength(10);
             builder.Property(e => e.Phone).HasMaxLength(15);
             builder.Property(e => e.IsDeleted)
                             .HasDefaultValue(false);

        }
    }
}
