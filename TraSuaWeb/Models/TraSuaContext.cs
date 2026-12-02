using System.Data.Entity;

namespace TraSuaWeb.Models
{
    // Entity Framework 6 - Code First tro vao database co san (tao bang bang file SQL)
    public class TraSuaContext : DbContext
    {
        public TraSuaContext() : base("name=TraSuaContext")
        {
            // Khong de EF tu tao/sua database; DB do file script.sql quan ly
            Database.SetInitializer<TraSuaContext>(null);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}
