using Microsoft.EntityFrameworkCore;
using AdminPanel.Models;
using System.Text.Json;

namespace AdminPanel.Data;

public class AdminPanelDbContext : DbContext
{
    public AdminPanelDbContext(DbContextOptions<AdminPanelDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<FormSubmission> FormSubmissions { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<ChargingSession> ChargingSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure JSON columns for complex types
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.BrandAccess)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Permissions)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, List<string>>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, List<string>>()
                )
                .HasColumnType("json");

            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<FormSubmission>(entity =>
        {
            entity.Property(e => e.Data)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Attachments)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Notes)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<FormNote>>(v, (JsonSerializerOptions?)null) ?? new List<FormNote>()
                )
                .HasColumnType("json");

            entity.HasIndex(e => new { e.Type, e.Brand, e.Status });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.OwnsOne(e => e.Pricing, pricing =>
            {
                pricing.Property(p => p.B2CPrice).HasColumnType("decimal(18,2)");
                pricing.Property(p => p.B2BBasePrice).HasColumnType("decimal(18,2)");
                pricing.Property(p => p.CostPrice).HasColumnType("decimal(18,2)");
                pricing.Property(p => p.MarginPercent).HasColumnType("decimal(5,2)");
            });

            entity.OwnsOne(e => e.Inventory, inventory =>
            {
                inventory.Property(i => i.TotalStock);
                inventory.Property(i => i.Available);
                inventory.Property(i => i.Reserved);
                inventory.Property(i => i.ReorderLevel);
            });

            entity.OwnsOne(e => e.Performance, performance =>
            {
                performance.Property(p => p.Views30d);
                performance.Property(p => p.Inquiries30d);
                performance.Property(p => p.Quotes30d);
                performance.Property(p => p.ConversionRate).HasColumnType("decimal(5,4)");
            });

            entity.OwnsOne(e => e.Availability, availability =>
            {
                availability.Property(a => a.InStock);
                availability.Property(a => a.LeadTimeDays);
                availability.Property(a => a.Regions)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                    )
                    .HasColumnType("json");
            });

            entity.Property(e => e.Specifications)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Variants)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<ProductVariant>>(v, (JsonSerializerOptions?)null) ?? new List<ProductVariant>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Images)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Documents)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>()
                )
                .HasColumnType("json");

            entity.HasIndex(e => new { e.Brand, e.Category, e.Status });
        });

        modelBuilder.Entity<Station>(entity =>
        {
            entity.Property(e => e.Latitude).HasColumnType("decimal(10,8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");

            entity.Property(e => e.Chargers)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<Charger>>(v, (JsonSerializerOptions?)null) ?? new List<Charger>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Hours)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Images)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.Amenities)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.Property(e => e.BrandVisibility)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .HasColumnType("json");

            entity.OwnsOne(e => e.Contact, contact =>
            {
                contact.Property(c => c.Phone).HasMaxLength(50);
                contact.Property(c => c.Email).HasMaxLength(255);
                contact.Property(c => c.SocialLinks)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
                    )
                    .HasColumnType("json");
            });

            entity.HasIndex(e => new { e.Latitude, e.Longitude });
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<ChargingSession>(entity =>
        {
            entity.Property(e => e.EnergyConsumed).HasColumnType("decimal(10,3)");
            entity.Property(e => e.TotalCost).HasColumnType("decimal(10,2)");
            entity.Property(e => e.MaxChargingAmount).HasColumnType("decimal(10,2)");
            
            entity.Property(e => e.SessionData)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>()
                )
                .HasColumnType("json");

            entity.HasIndex(e => new { e.StationId, e.Status, e.StartTime });
            entity.HasIndex(e => new { e.UserId, e.StartTime });
            entity.HasIndex(e => e.StartTime);
            entity.HasIndex(e => e.Status);
        });
    }
}