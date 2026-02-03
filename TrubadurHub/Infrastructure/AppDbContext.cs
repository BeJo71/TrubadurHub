using Domain;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure;

public sealed class AppDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Gig> Gigs => Set<Gig>();
    public DbSet<BookingRequest> Bookings => Set<BookingRequest>();

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Domain.Models.Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Domain.Models.NewsPosts> NewsPosts => Set<Domain.Models.NewsPosts>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b); 
        
        b.Entity<Gig>(e =>
        {
            e.ToTable("Gigs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Venue).HasMaxLength(200).IsRequired();
            e.Property(x => x.City).HasMaxLength(120).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.DateUtc).IsRequired();
            e.Property(x => x.Address).HasMaxLength(300);
        });

        b.Entity<BookingRequest>(e =>
        {
            e.ToTable("Bookings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.ContactName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.Message).HasMaxLength(1000);
            e.Property(x => x.RequestedDateUtc).IsRequired();
            e.Property(x => x.IsHandled).HasDefaultValue(false);
        });

        b.Entity<Product>(e =>
        {
            e.ToTable("Products");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            e.Property(x => x.Stock).IsRequired();
            e.Property(x => x.ImageUrl).HasMaxLength(500);
            e.Property(x => x.Description).HasMaxLength(1000);
        });

        b.Entity<Order>(e =>
        {
            e.ToTable("Orders");
            e.HasKey(x => x.Id);
            e.Property(x => x.CustomerEmail).HasMaxLength(200).IsRequired();
            e.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            e.Property(x => x.ShippingAddress).HasMaxLength(500).IsRequired();
            e.Property(x => x.Total).HasColumnType("decimal(10,2)");
            e.Property(x => x.CreatedUtc).IsRequired();
            e.Property(x => x.ShippingCost).HasColumnType("decimal(10,2)");
            e.Property(x => x.GrandTotal).HasColumnType("decimal(10,2)");

            e.HasMany(x => x.Items)
             .WithOne()
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<OrderItem>(e =>
        {
            e.ToTable("OrderItems");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)");
            e.Property(x => x.Quantity).IsRequired();
        });

        b.Entity<Domain.Models.NewsPosts>(e =>
        {
            e.ToTable("NewsPosts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Body).HasMaxLength(20000);
            e.Property(x => x.PublishedUtc).IsRequired();
            e.Property(x => x.IsPublished).IsRequired();
            e.Property(x => x.MediaUrl).HasMaxLength(500);
            e.Property(x => x.MediaType).HasMaxLength(20);
        });
    }
}

