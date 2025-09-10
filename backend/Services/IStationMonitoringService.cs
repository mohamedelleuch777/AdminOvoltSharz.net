using AdminPanel.Models;

namespace AdminPanel.Services;

public interface IStationMonitoringService
{
    Task<StationHealthReport> GetStationHealthAsync(string stationId);
    Task<List<StationHealthReport>> GetAllStationsHealthAsync();
    Task<bool> UpdateStationHeartbeatAsync(string stationId, StationHeartbeat heartbeat);
    Task<List<Station>> GetOfflineStationsAsync(TimeSpan offlineThreshold);
    Task<List<Station>> GetStationsRequiringMaintenanceAsync();
    Task<StationStatusMetrics> GetStationMetricsAsync(string stationId, DateTime fromDate, DateTime toDate);
    Task<SystemHealthSummary> GetSystemHealthSummaryAsync();
}

public class StationHealthReport
{
    public string StationId { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime LastHeartbeat { get; set; }
    public bool IsOnline { get; set; }
    public List<ChargerHealth> ChargerHealths { get; set; } = new();
    public Dictionary<string, object> SystemMetrics { get; set; } = new();
    public List<string> Alerts { get; set; } = new();
}

public class ChargerHealth
{
    public string ChargerId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double Voltage { get; set; }
    public double Current { get; set; }
    public DateTime LastStatusUpdate { get; set; }
    public List<string> Errors { get; set; } = new();
    public bool RequiresMaintenance { get; set; }
}

public class StationHeartbeat
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = string.Empty;
    public Dictionary<string, ChargerStatus> ChargerStatuses { get; set; } = new();
    public Dictionary<string, object> SystemMetrics { get; set; } = new();
}

public class ChargerStatus
{
    public string Status { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double Voltage { get; set; }
    public double Current { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class StationStatusMetrics
{
    public string StationId { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public double UptimePercentage { get; set; }
    public int TotalSessions { get; set; }
    public double AverageSessionDuration { get; set; }
    public double TotalEnergyDispensed { get; set; }
    public int MaintenanceEvents { get; set; }
    public List<OutageEvent> Outages { get; set; } = new();
}

public class OutageEvent
{
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public TimeSpan Duration => (EndTime ?? DateTime.UtcNow) - StartTime;
    public string Reason { get; set; } = string.Empty;
    public List<string> AffectedChargers { get; set; } = new();
}

public class SystemHealthSummary
{
    public int TotalStations { get; set; }
    public int OnlineStations { get; set; }
    public int OfflineStations { get; set; }
    public int MaintenanceStations { get; set; }
    public int TotalChargers { get; set; }
    public int AvailableChargers { get; set; }
    public int OccupiedChargers { get; set; }
    public int OfflineChargers { get; set; }
    public double SystemUptimePercentage { get; set; }
    public List<string> CriticalAlerts { get; set; } = new();
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}