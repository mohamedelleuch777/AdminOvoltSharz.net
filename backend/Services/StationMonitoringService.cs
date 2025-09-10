using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.Models;

namespace AdminPanel.Services;

public class StationMonitoringService : IStationMonitoringService
{
    private readonly AdminPanelDbContext _context;
    private readonly ILogger<StationMonitoringService> _logger;
    private readonly TimeSpan _defaultOfflineThreshold = TimeSpan.FromMinutes(5);

    public StationMonitoringService(AdminPanelDbContext context, ILogger<StationMonitoringService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<StationHealthReport> GetStationHealthAsync(string stationId)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null)
        {
            throw new ArgumentException($"Station with ID {stationId} not found");
        }

        var lastHeartbeat = await GetLastHeartbeatAsync(stationId);
        var isOnline = lastHeartbeat != null && (DateTime.UtcNow - lastHeartbeat.Value) < _defaultOfflineThreshold;

        var chargerHealths = station.Chargers.Select(c => new ChargerHealth
        {
            ChargerId = c.Id,
            Status = c.Status,
            LastStatusUpdate = DateTime.UtcNow, // In real implementation, this would come from monitoring data
            RequiresMaintenance = ShouldChargerRequireMaintenance(c)
        }).ToList();

        var alerts = GenerateStationAlerts(station, isOnline, chargerHealths);

        return new StationHealthReport
        {
            StationId = station.Id,
            StationName = station.Name,
            Status = station.Status,
            LastHeartbeat = lastHeartbeat ?? DateTime.MinValue,
            IsOnline = isOnline,
            ChargerHealths = chargerHealths,
            Alerts = alerts
        };
    }

    public async Task<List<StationHealthReport>> GetAllStationsHealthAsync()
    {
        var stations = await _context.Stations.ToListAsync();
        var healthReports = new List<StationHealthReport>();

        foreach (var station in stations)
        {
            try
            {
                var healthReport = await GetStationHealthAsync(station.Id);
                healthReports.Add(healthReport);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting health report for station {StationId}", station.Id);
                
                // Add a basic error report
                healthReports.Add(new StationHealthReport
                {
                    StationId = station.Id,
                    StationName = station.Name,
                    Status = "error",
                    IsOnline = false,
                    Alerts = new List<string> { "Unable to retrieve station health data" }
                });
            }
        }

        return healthReports;
    }

    public async Task<bool> UpdateStationHeartbeatAsync(string stationId, StationHeartbeat heartbeat)
    {
        try
        {
            // In a real implementation, this would store heartbeat data in a separate monitoring table
            // For now, we'll update the station's UpdatedAt timestamp and status
            var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
            if (station == null) return false;

            station.UpdatedAt = heartbeat.Timestamp;
            station.Status = heartbeat.Status;

            // Update charger statuses
            foreach (var chargerStatus in heartbeat.ChargerStatuses)
            {
                var charger = station.Chargers.FirstOrDefault(c => c.Id == chargerStatus.Key);
                if (charger != null)
                {
                    charger.Status = chargerStatus.Value.Status;
                }
            }

            await _context.SaveChangesAsync();
            
            _logger.LogDebug("Heartbeat updated for station {StationId} at {Timestamp}", stationId, heartbeat.Timestamp);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating heartbeat for station {StationId}", stationId);
            return false;
        }
    }

    public async Task<List<Station>> GetOfflineStationsAsync(TimeSpan offlineThreshold)
    {
        var cutoffTime = DateTime.UtcNow.Subtract(offlineThreshold);
        return await _context.Stations
            .Where(s => s.UpdatedAt < cutoffTime || s.Status == "offline")
            .ToListAsync();
    }

    public async Task<List<Station>> GetStationsRequiringMaintenanceAsync()
    {
        return await _context.Stations
            .Where(s => s.Status == "maintenance" || 
                       s.Chargers.Any(c => c.Status == "maintenance"))
            .ToListAsync();
    }

    public async Task<StationStatusMetrics> GetStationMetricsAsync(string stationId, DateTime fromDate, DateTime toDate)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null)
        {
            throw new ArgumentException($"Station with ID {stationId} not found");
        }

        // In a real implementation, this would pull data from a time-series database
        // For now, we'll return mock metrics based on the current station state
        var totalHours = (toDate - fromDate).TotalHours;
        var uptimePercentage = station.Status == "operational" ? 98.5 : 
                              station.Status == "maintenance" ? 85.0 : 
                              50.0; // offline or other issues

        return new StationStatusMetrics
        {
            StationId = stationId,
            FromDate = fromDate,
            ToDate = toDate,
            UptimePercentage = uptimePercentage,
            TotalSessions = (int)(totalHours * 2.5), // Mock: avg 2.5 sessions per hour
            AverageSessionDuration = 35.5, // Mock: 35.5 minutes avg
            TotalEnergyDispensed = totalHours * 15.8, // Mock: 15.8 kWh per hour
            MaintenanceEvents = station.Status == "maintenance" ? 1 : 0,
            Outages = GenerateMockOutages(fromDate, toDate, station.Status)
        };
    }

    public async Task<SystemHealthSummary> GetSystemHealthSummaryAsync()
    {
        var stations = await _context.Stations.ToListAsync();
        var totalStations = stations.Count;
        var onlineStations = stations.Count(s => s.Status == "operational");
        var maintenanceStations = stations.Count(s => s.Status == "maintenance");
        var offlineStations = totalStations - onlineStations - maintenanceStations;

        var allChargers = stations.SelectMany(s => s.Chargers).ToList();
        var totalChargers = allChargers.Count;
        var availableChargers = allChargers.Count(c => c.Status == "available");
        var occupiedChargers = allChargers.Count(c => c.Status == "occupied");
        var offlineChargers = allChargers.Count(c => c.Status == "offline" || c.Status == "maintenance");

        var systemUptimePercentage = totalStations > 0 ? (double)onlineStations / totalStations * 100 : 100;

        var criticalAlerts = GenerateSystemCriticalAlerts(stations);

        return new SystemHealthSummary
        {
            TotalStations = totalStations,
            OnlineStations = onlineStations,
            OfflineStations = offlineStations,
            MaintenanceStations = maintenanceStations,
            TotalChargers = totalChargers,
            AvailableChargers = availableChargers,
            OccupiedChargers = occupiedChargers,
            OfflineChargers = offlineChargers,
            SystemUptimePercentage = systemUptimePercentage,
            CriticalAlerts = criticalAlerts
        };
    }

    private async Task<DateTime?> GetLastHeartbeatAsync(string stationId)
    {
        // In a real implementation, this would query a heartbeat/monitoring table
        // For now, we'll use the station's UpdatedAt timestamp
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        return station?.UpdatedAt;
    }

    private static bool ShouldChargerRequireMaintenance(Charger charger)
    {
        // Check if charger requires maintenance based on various factors
        if (charger.LastMaintenance.HasValue)
        {
            var daysSinceMaintenance = (DateTime.UtcNow - charger.LastMaintenance.Value).TotalDays;
            return daysSinceMaintenance > 90; // Maintenance required every 90 days
        }
        
        return true; // No maintenance record, so maintenance is required
    }

    private static List<string> GenerateStationAlerts(Station station, bool isOnline, List<ChargerHealth> chargerHealths)
    {
        var alerts = new List<string>();

        if (!isOnline)
        {
            alerts.Add("Station is offline - no recent heartbeat received");
        }

        if (station.Status == "maintenance")
        {
            alerts.Add("Station is under maintenance");
        }

        var maintenanceChargers = chargerHealths.Count(c => c.RequiresMaintenance);
        if (maintenanceChargers > 0)
        {
            alerts.Add($"{maintenanceChargers} charger(s) require maintenance");
        }

        var offlineChargers = chargerHealths.Count(c => c.Status == "offline" || c.Status == "maintenance");
        if (offlineChargers > 0)
        {
            alerts.Add($"{offlineChargers} charger(s) are offline");
        }

        return alerts;
    }

    private static List<string> GenerateSystemCriticalAlerts(List<Station> stations)
    {
        var alerts = new List<string>();
        
        var offlineStations = stations.Count(s => s.Status == "offline");
        if (offlineStations > 0)
        {
            alerts.Add($"{offlineStations} stations are offline");
        }

        var maintenanceStations = stations.Count(s => s.Status == "maintenance");
        if (maintenanceStations > stations.Count * 0.2) // More than 20% in maintenance
        {
            alerts.Add($"High number of stations under maintenance: {maintenanceStations}");
        }

        return alerts;
    }

    private static List<OutageEvent> GenerateMockOutages(DateTime fromDate, DateTime toDate, string stationStatus)
    {
        var outages = new List<OutageEvent>();
        
        if (stationStatus == "offline" || stationStatus == "maintenance")
        {
            outages.Add(new OutageEvent
            {
                StartTime = fromDate.AddDays(1),
                EndTime = fromDate.AddDays(1).AddHours(2),
                Reason = stationStatus == "maintenance" ? "Scheduled maintenance" : "Connection issue",
                AffectedChargers = new List<string> { "charger-1", "charger-2" }
            });
        }

        return outages;
    }
}