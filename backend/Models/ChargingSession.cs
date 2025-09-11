using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminPanel.Models
{
    public class ChargingSession
    {
        [Key]
        public string Id { get; set; } = string.Empty;
        
        [Required]
        public string StationId { get; set; } = string.Empty;
        
        [ForeignKey("StationId")]
        public Station Station { get; set; } = null!;
        
        [Required]
        public string ChargerId { get; set; } = string.Empty;
        
        // We'll store charger info directly since Charger is embedded in Station
        public string ChargerType { get; set; } = string.Empty;
        public string ConnectorType { get; set; } = string.Empty;
        public int PowerKW { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        
        public string? UserCardId { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        public DateTime? EndTime { get; set; }
        
        public decimal? EnergyConsumed { get; set; } // in kWh
        
        public decimal? TotalCost { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // starting, active, completed, failed, cancelled
        
        public string? FailureReason { get; set; }
        
        [MaxLength(50)]
        public string? BrandCode { get; set; }
        
        public decimal? MaxChargingAmount { get; set; } // Maximum cost limit
        
        public TimeSpan? MaxChargingTime { get; set; } // Maximum time limit
        
        // JSON field for additional session data (real-time metrics, etc.)
        [Column(TypeName = "json")]
        public Dictionary<string, object>? SessionData { get; set; }
        
        [Required]
        public DateTime CreatedAt { get; set; }
        
        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}