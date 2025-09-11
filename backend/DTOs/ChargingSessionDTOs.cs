using System.ComponentModel.DataAnnotations;

namespace AdminPanel.DTOs
{
    // Request DTOs
    public class CreateChargingSessionRequest
    {
        [Required]
        public string StationId { get; set; } = string.Empty;
        
        [Required]
        public string ChargerId { get; set; } = string.Empty;
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        public string? UserCardId { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        public decimal? MaxChargingAmount { get; set; }
        
        public TimeSpan? MaxChargingTime { get; set; }
        
        public string? BrandCode { get; set; }
    }

    public class UpdateChargingSessionRequest
    {
        public DateTime? EndTime { get; set; }
        
        public decimal? EnergyConsumed { get; set; }
        
        public decimal? TotalCost { get; set; }
        
        public string Status { get; set; } = string.Empty;
        
        public string? FailureReason { get; set; }
        
        public Dictionary<string, object>? SessionData { get; set; }
    }

    public class ChargingSessionSearchRequest
    {
        public int Page { get; set; } = 1;
        public int PerPage { get; set; } = 20;
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? StationId { get; set; }
        public string? UserId { get; set; }
        public string? BrandCode { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public string SortBy { get; set; } = "startTime";
        public string SortOrder { get; set; } = "desc";
    }

    public class SessionRealtimeUpdateRequest
    {
        [Required]
        public string SessionId { get; set; } = string.Empty;
        
        public decimal? CurrentPower { get; set; }
        
        public decimal? CurrentVoltage { get; set; }
        
        public decimal? CurrentCurrent { get; set; }
        
        public decimal? EnergyConsumedSoFar { get; set; }
        
        public TimeSpan? ElapsedTime { get; set; }
        
        public decimal? EstimatedTimeRemaining { get; set; }
        
        public string? Status { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    // Response DTOs
    public class ChargingSessionDto
    {
        public string Id { get; set; } = string.Empty;
        public string StationId { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string ChargerId { get; set; } = string.Empty;
        public string ChargerName { get; set; } = string.Empty;
        public string ConnectorType { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string? UserCardId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan? Duration { get; set; }
        public decimal? EnergyConsumed { get; set; }
        public decimal? TotalCost { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? FailureReason { get; set; }
        public string? BrandCode { get; set; }
        public decimal? MaxChargingAmount { get; set; }
        public TimeSpan? MaxChargingTime { get; set; }
        public Dictionary<string, object>? SessionData { get; set; }
        public ChargingSessionRealtimeDto? RealtimeData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ChargingSessionRealtimeDto
    {
        public decimal? CurrentPower { get; set; }
        public decimal? CurrentVoltage { get; set; }
        public decimal? CurrentCurrent { get; set; }
        public decimal? EnergyConsumedSoFar { get; set; }
        public TimeSpan? ElapsedTime { get; set; }
        public decimal? EstimatedTimeRemaining { get; set; }
        public string? Status { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ChargingSessionStatsDto
    {
        public int TotalSessions { get; set; }
        public int ActiveSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int FailedSessions { get; set; }
        public decimal TotalEnergyConsumed { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageSessionDuration { get; set; }
        public decimal AverageEnergyPerSession { get; set; }
        public Dictionary<string, int> SessionsByStatus { get; set; } = new();
        public Dictionary<string, int> SessionsByBrand { get; set; } = new();
        public Dictionary<string, decimal> RevenueByBrand { get; set; } = new();
    }

    public class SessionHistoryDto
    {
        public string Id { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string ChargerName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? EnergyConsumed { get; set; }
        public decimal? TotalCost { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? BrandCode { get; set; }
    }

    public class ActiveSessionDto
    {
        public string Id { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string ChargerName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public TimeSpan ElapsedTime { get; set; }
        public decimal? EnergyConsumedSoFar { get; set; }
        public decimal? CurrentPower { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? BrandCode { get; set; }
        public decimal? EstimatedTimeRemaining { get; set; }
    }
}