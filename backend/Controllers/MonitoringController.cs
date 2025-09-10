using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.DTOs;
using AdminPanel.Services;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/admin/v1/monitoring")]
[Authorize]
public class MonitoringController : ControllerBase
{
    private readonly IStationMonitoringService _monitoringService;
    private readonly ILogger<MonitoringController> _logger;

    public MonitoringController(IStationMonitoringService monitoringService, ILogger<MonitoringController> logger)
    {
        _monitoringService = monitoringService;
        _logger = logger;
    }

    [HttpGet("system/health")]
    public async Task<ActionResult<ApiResponse<SystemHealthSummary>>> GetSystemHealth()
    {
        try
        {
            var summary = await _monitoringService.GetSystemHealthSummaryAsync();
            return Ok(ApiResponse<SystemHealthSummary>.Success(summary));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting system health summary");
            return StatusCode(500, ApiResponse<SystemHealthSummary>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving system health"));
        }
    }

    [HttpGet("stations/health")]
    public async Task<ActionResult<ApiResponse<List<StationHealthReport>>>> GetAllStationsHealth()
    {
        try
        {
            var healthReports = await _monitoringService.GetAllStationsHealthAsync();
            return Ok(ApiResponse<List<StationHealthReport>>.Success(healthReports));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all stations health");
            return StatusCode(500, ApiResponse<List<StationHealthReport>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving stations health"));
        }
    }

    [HttpGet("stations/{stationId}/health")]
    public async Task<ActionResult<ApiResponse<StationHealthReport>>> GetStationHealth(string stationId)
    {
        try
        {
            var healthReport = await _monitoringService.GetStationHealthAsync(stationId);
            return Ok(ApiResponse<StationHealthReport>.Success(healthReport));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationHealthReport>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting station health for {StationId}", stationId);
            return StatusCode(500, ApiResponse<StationHealthReport>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving station health"));
        }
    }

    [HttpPost("stations/{stationId}/heartbeat")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateStationHeartbeat(string stationId, [FromBody] StationHeartbeat heartbeat)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "Invalid heartbeat data",
                    ModelState));
            }

            var success = await _monitoringService.UpdateStationHeartbeatAsync(stationId, heartbeat);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "STATION_NOT_FOUND", 
                    "Station not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "Heartbeat updated successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating heartbeat for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while updating heartbeat"));
        }
    }

    [HttpGet("stations/offline")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> GetOfflineStations([FromQuery] int thresholdMinutes = 5)
    {
        try
        {
            var threshold = TimeSpan.FromMinutes(thresholdMinutes);
            var offlineStations = await _monitoringService.GetOfflineStationsAsync(threshold);
            
            var stationDtos = offlineStations.Select(s => new StationDto
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Status = s.Status,
                Chargers = s.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = s.Hours,
                Contact = new StationContactDto
                {
                    Phone = s.Contact.Phone,
                    Email = s.Contact.Email,
                    SocialLinks = s.Contact.SocialLinks
                },
                Images = s.Images,
                Amenities = s.Amenities,
                BrandVisibility = s.BrandVisibility,
                CreatedById = s.CreatedById,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList();

            return Ok(ApiResponse<List<StationDto>>.Success(stationDtos));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting offline stations");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving offline stations"));
        }
    }

    [HttpGet("stations/maintenance")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> GetStationsRequiringMaintenance()
    {
        try
        {
            var maintenanceStations = await _monitoringService.GetStationsRequiringMaintenanceAsync();
            
            var stationDtos = maintenanceStations.Select(s => new StationDto
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Status = s.Status,
                Chargers = s.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = s.Hours,
                Contact = new StationContactDto
                {
                    Phone = s.Contact.Phone,
                    Email = s.Contact.Email,
                    SocialLinks = s.Contact.SocialLinks
                },
                Images = s.Images,
                Amenities = s.Amenities,
                BrandVisibility = s.BrandVisibility,
                CreatedById = s.CreatedById,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList();

            return Ok(ApiResponse<List<StationDto>>.Success(stationDtos));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stations requiring maintenance");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving maintenance stations"));
        }
    }

    [HttpGet("stations/{stationId}/metrics")]
    public async Task<ActionResult<ApiResponse<StationStatusMetrics>>> GetStationMetrics(
        string stationId, 
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        try
        {
            // Default to last 30 days if no dates provided
            var from = fromDate ?? DateTime.UtcNow.AddDays(-30);
            var to = toDate ?? DateTime.UtcNow;

            var metrics = await _monitoringService.GetStationMetricsAsync(stationId, from, to);
            return Ok(ApiResponse<StationStatusMetrics>.Success(metrics));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationStatusMetrics>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting metrics for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<StationStatusMetrics>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving station metrics"));
        }
    }

    // Health check endpoint for the monitoring service itself
    [HttpGet("health")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<object>> HealthCheck()
    {
        return Ok(ApiResponse<object>.Success(new 
        { 
            status = "healthy", 
            timestamp = DateTime.UtcNow,
            service = "monitoring"
        }));
    }
}