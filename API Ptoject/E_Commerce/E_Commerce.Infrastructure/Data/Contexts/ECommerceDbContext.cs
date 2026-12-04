

using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace E_Commerce.Infrastructure.Data.Contexts
{
    public class ECommerceDbContext: DbContext
    {
        public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        public DbSet<Product>   Products { set; get; }
        public DbSet<ProductBrand>   ProductsBrand { set; get; }
        public DbSet<ProductType>   ProductsType { set; get; }
    }
}
