using Microsoft.EntityFrameworkCore;
using ShopSphere.Models;

namespace ShopSphere.Data
{
    public class ShopSphereDbContext : DbContext
    {
        public ShopSphereDbContext(DbContextOptions<ShopSphereDbContext> options) 
            : base(options)
        {
        }

        /*-----------Identity Module-------------*/
        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }


        /*--------------Seller Module---------------*/
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<SellerStore> SellerStores { get; set; }


        /*------------Product Module--------------*/
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }


        /*--------------Inventory Module---------------*/
        public DbSet<Inventory> Inventories { get; set; }


        /*----------------Order Module-------------------*/
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }


        /*------------------Payment & Shipment----------------------*/
        public DbSet<PaymentReference> PaymentReferences { get; set; }
        public DbSet<Shipment> Shipments { get; set; }


        /*----------------Returns Module----------------------*/
        public DbSet<ReturnRequest> ReturnRequests { get; set; }
        public DbSet<Refund> Refunds { get; set; }
        public DbSet<Dispute> Disputes { get; set; }


        /*----------------------Analytics----------------*/
        public DbSet<MarketplaceReport> MarketplaceReports { get; set; }


        /*------------------Notification-------------------*/
        public DbSet<Notification> Notifications { get; set; }




        /*----Manual Configuration how the data should behave and to remove cascading errors-------*/


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*------Product can not be deleted if order item exist---*/

            // OrderItem -> Product (Prevent cascade delete)
            modelBuilder.Entity<OrderItem>()
                .HasOne(o => o.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(o => o.ProductID)
                .OnDelete(DeleteBehavior.Restrict);

            /*------Seller can not be deleted if Product exist---*/

            // Product -> Seller
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SellerID)
                .OnDelete(DeleteBehavior.Restrict);

            /*------Product can not be deleted if Inventory exist---*/

            // Inventory -> Product
            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Product)
                .WithOne(p => p.Inventory)
                .HasForeignKey<Inventory>(i => i.ProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
