using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models;

public class Product
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    
    [MaxLength(20)]
    public string Segment { get; set; } = "b2c";
    
    [MaxLength(100)]
    public string Brand { get; set; } = "sharz";
    
    [MaxLength(20)]
    public string Status { get; set; } = "draft";
    
    public ProductPricing Pricing { get; set; } = new();
    
    public Dictionary<string, object> Specifications { get; set; } = new();
    
    public List<ProductVariant> Variants { get; set; } = new();
    
    public ProductAvailability Availability { get; set; } = new();
    
    public List<string> Images { get; set; } = new();
    
    public Dictionary<string, object> Documents { get; set; } = new();
    
    public ProductInventory Inventory { get; set; } = new();
    
    public ProductPerformance Performance { get; set; } = new();
    
    public string CreatedById { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class ProductPricing
{
    public decimal B2CPrice { get; set; } = 0;
    public decimal B2BBasePrice { get; set; } = 0;
    public decimal CostPrice { get; set; } = 0;
    public decimal MarginPercent { get; set; } = 0;
}

public class ProductVariant
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object> Attributes { get; set; } = new();
    public decimal PriceModifier { get; set; } = 0;
    public int Stock { get; set; } = 0;
}

public class ProductAvailability
{
    public bool InStock { get; set; } = true;
    public int LeadTimeDays { get; set; } = 0;
    public List<string> Regions { get; set; } = new();
}

public class ProductInventory
{
    public int TotalStock { get; set; } = 0;
    public int Available { get; set; } = 0;
    public int Reserved { get; set; } = 0;
    public int ReorderLevel { get; set; } = 20;
}

public class ProductPerformance
{
    public int Views30d { get; set; } = 0;
    public int Inquiries30d { get; set; } = 0;
    public int Quotes30d { get; set; } = 0;
    public double ConversionRate { get; set; } = 0;
}