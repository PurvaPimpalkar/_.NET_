using Infoway.ShoeWorld.Models;
using Microsoft.EntityFrameworkCore;

namespace Infoway.ShoeWorld.Dal
{
    public class ShoeWorldDbContext : DbContext
    {
        public ShoeWorldDbContext()
                {
                    
                }

        public ShoeWorldDbContext(DbContextOptions<ShoeWorldDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL("Server=localhost;Port=3306; Database=ShoeWorldDb;User Id=root; Password=root;");
            }
        }
    }
}
