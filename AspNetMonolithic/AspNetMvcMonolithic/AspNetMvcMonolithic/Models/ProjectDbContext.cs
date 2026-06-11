using Microsoft.EntityFrameworkCore;
using AspNetMvcMonolithic.Models.DomainModels.OrderAggregats;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggregats;
using AspNetMvcMonolithic.Models.DomainModels.CustomerAggregats;
using AspNetMvcMonolithic.Models.DomainModels.OrderHeaderAggregats;


namespace AspNetMvcMonolithic.Models
{
    public class ProjectDbContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.\\NEWLOCALHOST;Database=AspMasterDetail;Trusted_Connection=True;TrustServerCertificate=True;");

            }
             
        }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تنظیمات مربوط به مشتری (Customer)
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasQueryFilter(e => !e.IsDeleted);
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NationalCode).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Phone).HasMaxLength(15);
                entity.Property(e => e.IsDeleted)
                                .HasDefaultValue(false);

            });

            // تنظیمات مربوط به محصول (Product)
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasQueryFilter(e => !e.IsDeleted);
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IsDeleted)
                                .HasDefaultValue(false);
            });

            // تنظیمات مربوط به سفارش (Order)
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasQueryFilter(e => !e.IsDeleted);
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ShipName).HasMaxLength(200);
                entity.Property(e => e.IsDeleted)
                                .HasDefaultValue(false);

                // رابطه یک به چند: هر مشتری می‌تواند چندین سفارش داشته باشد
                entity.HasOne(d => d.Customer)
                    .WithMany() // اگر در کلاس Customer لیستی از Orderها نداری، این را خالی بگذار
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict); // حذف مشتری نباید باعث حذف سفارش‌ها شود
            });

            // تنظیمات مربوط به جزئیات سفارش (OrderDetail)
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Discount);

                // رابطه یک به چند: هر سفارش شامل چندین جزئیات است
                entity.HasOne(d => d.Order)
                    .WithMany(p => p.OrderDetailList) // دقت کن نام پروپرتی در کلاس Order همین باشد
                    .HasForeignKey(d => d.OrderId)
                    .OnDelete(DeleteBehavior.Cascade); // با حذف سفارش، جزئیاتش هم حذف شود

                // رابطه یک به چند: هر ردیف جزئیات مربوط به یک محصول است
                entity.HasOne(d => d.Product)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }


    }
}
