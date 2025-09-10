using System.ComponentModel.DataAnnotations;
using AdminPanel.Models;

namespace AdminPanel.DTOs;

public class StationDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<ChargerDto> Chargers { get; set; } = new();
    public Dictionary<string, string> Hours { get; set; } = new();
    public StationContactDto Contact { get; set; } = new();
    public List<string> Images { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public List<string> BrandVisibility { get; set; } = new();
    public string CreatedById { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TotalChargers => Chargers.Count;
    public int AvailableChargers => Chargers.Count(c => c.Status == "available");
}

public class ChargerDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int PowerKW { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ConnectorType { get; set; } = string.Empty;
    public DateTime? LastMaintenance { get; set; }
}

public class StationContactDto
{
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Dictionary<string, string> SocialLinks { get; set; } = new();
}

public class CreateStationRequest
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }
    
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }
    
    [MaxLength(20)]
    public string Status { get; set; } = "operational";
    
    public List<CreateChargerRequest> Chargers { get; set; } = new();
    public Dictionary<string, string> Hours { get; set; } = new();
    public CreateStationContactRequest Contact { get; set; } = new();
    public List<string> Images { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public List<string> BrandVisibility { get; set; } = new() { "ovolt", "sharz" };
}

public class UpdateStationRequest
{
    [MaxLength(255)]
    public string? Name { get; set; }
    
    public string? Address { get; set; }
    
    [Range(-90, 90)]
    public double? Latitude { get; set; }
    
    [Range(-180, 180)]
    public double? Longitude { get; set; }
    
    [MaxLength(20)]
    public string? Status { get; set; }
    
    public List<CreateChargerRequest>? Chargers { get; set; }
    public Dictionary<string, string>? Hours { get; set; }
    public CreateStationContactRequest? Contact { get; set; }
    public List<string>? Images { get; set; }
    public List<string>? Amenities { get; set; }
    public List<string>? BrandVisibility { get; set; }
}

public class CreateChargerRequest
{
    [Required]
    [MaxLength(10)]
    public string Type { get; set; } = string.Empty;
    
    [Required]
    [Range(1, 1000)]
    public int PowerKW { get; set; }
    
    [MaxLength(20)]
    public string Status { get; set; } = "available";
    
    [Required]
    [MaxLength(20)]
    public string ConnectorType { get; set; } = string.Empty;
    
    public DateTime? LastMaintenance { get; set; }
}

public class CreateStationContactRequest
{
    [Phone]
    public string? Phone { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    public Dictionary<string, string> SocialLinks { get; set; } = new();
}

public class StationSearchRequest
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public List<string>? BrandVisibility { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? RadiusKm { get; set; }
    public int Page { get; set; } = 1;
    public int PerPage { get; set; } = 20;
    public string SortBy { get; set; } = "name";
    public string SortOrder { get; set; } = "asc";
}

public class UpdateChargerStatusRequest
{
    [Required]
    public string ChargerId { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = string.Empty;
    
    public DateTime? LastMaintenance { get; set; }
}