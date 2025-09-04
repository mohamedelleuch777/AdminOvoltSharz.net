using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models;

public class Station
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    public double Latitude { get; set; }
    
    public double Longitude { get; set; }
    
    [MaxLength(20)]
    public string Status { get; set; } = "operational";
    
    public List<Charger> Chargers { get; set; } = new();
    
    public Dictionary<string, string> Hours { get; set; } = new();
    
    public StationContact Contact { get; set; } = new();
    
    public List<string> Images { get; set; } = new();
    
    public List<string> Amenities { get; set; } = new();
    
    public List<string> BrandVisibility { get; set; } = new() { "ovolt", "sharz" };
    
    public string CreatedById { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Charger
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty; // AC, DC
    public int PowerKW { get; set; }
    public string Status { get; set; } = "available"; // available, occupied, maintenance, offline
    public string ConnectorType { get; set; } = string.Empty; // Type2, CCS, CHAdeMO
    public DateTime? LastMaintenance { get; set; }
}

public class StationContact
{
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Dictionary<string, string> SocialLinks { get; set; } = new();
}