using Bogus;
using ProvaPub.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace ProvaPub.Infrastructure.Repository
{
    public class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<RandomNumberEntity> Numbers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasData(getCustomerSeed());

            modelBuilder.Entity<Product>()
                .HasData(getProductSeed());

            modelBuilder.Entity<RandomNumberEntity>()
                .HasIndex(s => s.Number)
                .IsUnique();

            modelBuilder.Entity<Order>(b =>
            {
                b.Property(o => o.Value)
                 .HasPrecision(18, 2);

                b.Property(o => o.OrderDate)
                 .HasColumnType("datetime2");
            });
        }

        private Customer[] getCustomerSeed()
        {
            List<Customer> result = new();
            for (int i = 0; i < 20; i++)
            {
                result.Add(new Customer()
                {
                    Id = i + 1,
                    Name = new Faker().Person.FullName,
                });
            }
            return result.ToArray();
        }
        private Product[] getProductSeed()
        {
            List<Product> result = new();
            for (int i = 0; i < 20; i++)
            {
                result.Add(new Product()
                {
                    Id = i + 1,
                    Name = new Faker().Commerce.ProductName()
                });
            }
            return result.ToArray();
        }
    }
}
