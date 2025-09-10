using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.DTOs;
using AdminPanel.Services;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/admin/v1/location")]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly ILocationService _locationService;
    private readonly ILogger<LocationController> _logger;

    public LocationController(ILocationService locationService, ILogger<LocationController> logger)
    {
        _locationService = locationService;
        _logger = logger;
    }

    [HttpGet("stations/nearby")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> FindNearbyStations(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusKm = 10.0,
        [FromQuery] List<string>? brands = null)
    {
        try
        {
            var stations = await _locationService.FindNearbyStationsAsync(latitude, longitude, radiusKm, brands);
            
            var stationDtos = stations.Select(s => new StationDto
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
            _logger.LogError(ex, "Error finding nearby stations");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while finding nearby stations"));
        }
    }

    [HttpGet("stations/with-distance")]
    public async Task<ActionResult<ApiResponse<List<StationWithDistance>>>> FindStationsWithDistance(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double maxDistanceKm = 50.0)
    {
        try
        {
            var stationsWithDistance = await _locationService.FindStationsWithDistanceAsync(latitude, longitude, maxDistanceKm);
            return Ok(ApiResponse<List<StationWithDistance>>.Success(stationsWithDistance));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding stations with distance");
            return StatusCode(500, ApiResponse<List<StationWithDistance>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while finding stations with distance"));
        }
    }

    [HttpPost("route/optimize")]
    public async Task<ActionResult<ApiResponse<RouteOptimizationResult>>> OptimizeRoute([FromBody] RouteOptimizationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<RouteOptimizationResult>.Failure(
                    "INVALID_INPUT", 
                    "Invalid route optimization request",
                    ModelState));
            }

            var result = await _locationService.OptimizeRouteAsync(request);
            return Ok(ApiResponse<RouteOptimizationResult>.Success(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing route");
            return StatusCode(500, ApiResponse<RouteOptimizationResult>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while optimizing the route"));
        }
    }

    [HttpPost("stations/along-route")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> FindStationsAlongRoute(
        [FromBody] List<Coordinate> routePoints,
        [FromQuery] double corridorWidthKm = 5.0)
    {
        try
        {
            if (routePoints == null || routePoints.Count < 2)
            {
                return BadRequest(ApiResponse<List<StationDto>>.Failure(
                    "INVALID_INPUT", 
                    "At least 2 route points are required"));
            }

            var stations = await _locationService.FindStationsAlongRouteAsync(routePoints, corridorWidthKm);
            
            var stationDtos = stations.Select(s => new StationDto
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
            _logger.LogError(ex, "Error finding stations along route");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while finding stations along the route"));
        }
    }

    [HttpGet("analytics/{regionId}")]
    public async Task<ActionResult<ApiResponse<LocationAnalytics>>> GetLocationAnalytics(string regionId)
    {
        try
        {
            var analytics = await _locationService.GetLocationAnalyticsAsync(regionId);
            return Ok(ApiResponse<LocationAnalytics>.Success(analytics));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting location analytics for region {RegionId}", regionId);
            return StatusCode(500, ApiResponse<LocationAnalytics>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving location analytics"));
        }
    }

    [HttpGet("distance")]
    public ActionResult<ApiResponse<double>> CalculateDistance(
        [FromQuery] double lat1,
        [FromQuery] double lon1,
        [FromQuery] double lat2,
        [FromQuery] double lon2)
    {
        try
        {
            var distance = _locationService.CalculateDistance(lat1, lon1, lat2, lon2);
            return Ok(ApiResponse<double>.Success(Math.Round(distance, 2)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating distance");
            return StatusCode(500, ApiResponse<double>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while calculating distance"));
        }
    }

    [HttpPost("optimization/station-locations")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> FindOptimalStationLocations(
        [FromBody] LocationOptimizationRequest request)
    {
        try
        {
            if (!ModelState.IsValid || request.DemandPoints == null || !request.DemandPoints.Any())
            {
                return BadRequest(ApiResponse<List<StationDto>>.Failure(
                    "INVALID_INPUT", 
                    "Valid demand points are required"));
            }

            var optimalStations = await _locationService.FindOptimalStationLocationsAsync(
                request.DemandPoints, request.MaxStations);
            
            var stationDtos = optimalStations.Select(s => new StationDto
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
            _logger.LogError(ex, "Error finding optimal station locations");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while finding optimal station locations"));
        }
    }

    [HttpPost("geofence/check")]
    public async Task<ActionResult<ApiResponse<GeofenceResult>>> CheckGeofence([FromBody] GeofenceCheckRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<GeofenceResult>.Failure(
                    "INVALID_INPUT", 
                    "Invalid geofence check request",
                    ModelState));
            }

            var result = await _locationService.CheckGeofenceAsync(
                request.Latitude, request.Longitude, request.Geofences);
            
            return Ok(ApiResponse<GeofenceResult>.Success(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking geofence");
            return StatusCode(500, ApiResponse<GeofenceResult>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while checking geofence"));
        }
    }
}

public class LocationOptimizationRequest
{
    public List<DemandPoint> DemandPoints { get; set; } = new();
    public int MaxStations { get; set; } = 10;
}

public class GeofenceCheckRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public List<Geofence> Geofences { get; set; } = new();
}