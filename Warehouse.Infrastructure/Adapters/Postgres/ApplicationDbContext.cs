namespace Warehouse.Infrastructure.Adapters.Postgres
{
    using Domain.Models;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    ///     Контекст базы данных
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        
        public DbSet<Resource> Resources { get; set; }
        
        public DbSet<Unit> Units { get; set; }
        
        public DbSet<Client> Clients { get; set; }
        
        public DbSet<Balance> Balances { get; set; }
        
        public DbSet<ReceiptDocument> ReceiptDocuments { get; set; }
        
        public DbSet<ReceiptResource> ReceiptResources { get; set; }
        
        public DbSet<ShipmentDocument> ShipmentDocuments { get; set; }
        
        public DbSet<ShipmentResource> ShipmentResources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Resource>().HasIndex(resource => resource.Name).IsUnique();
            modelBuilder.Entity<Unit>().HasIndex(unit => unit.Name).IsUnique();
            modelBuilder.Entity<Client>().HasIndex(client => client.Name).IsUnique();
            modelBuilder.Entity<ReceiptDocument>().HasIndex(receiptDocument => receiptDocument.Number).IsUnique();
            modelBuilder.Entity<ShipmentDocument>().HasIndex(shipmentDocument => shipmentDocument.Number).IsUnique();
        }
    }
}