using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartRestaurant.Domain.Entities;
using System.Reflection;

namespace SmartRestaurant.Infrastructure.Contexts
{
    //este es el contexto de la base de datos que se utilizará para interactuar con la base de datos.
    public class SmartRestaurantDbContext : DbContext
    {
        public SmartRestaurantDbContext(DbContextOptions<SmartRestaurantDbContext> options) : base(options)
        {
        }

        // Aquí irán los DbSets de las entidades.
        public DbSet<Reservation> Reservations => Set<Reservation>();

        public DbSet<Table> Tables => Set<Table>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Invoice> Invoices => Set<Invoice>();

        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();

        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Aplica automáticamente todas las configuraciones de Fluent API que estén en el ensamblado
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}