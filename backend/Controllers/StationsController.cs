using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AdminPanel.DTOs;
using AdminPanel.Services;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/admin/v1/stations")]
[Authorize]
public class StationsController : ControllerBase
{
    private readonly IStationService _stationService;
    private readonly ILogger<StationsController> _logger;

    public StationsController(IStationService stationService, ILogger<StationsController> logger)
    {
        _stationService = stationService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> GetStations([FromQuery] StationSearchRequest request)
    {
        try
        {
            var (stations, total) = await _stationService.GetStationsAsync(request);
            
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

            var meta = new PaginationMeta
            {
                Page = request.Page,
                PerPage = request.PerPage,
                Total = total
            };

            return Ok(ApiResponse<List<StationDto>>.Success(stationDtos, meta));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stations");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving stations"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StationDto>>> GetStation(string id)
    {
        try
        {
            var station = await _stationService.GetStationByIdAsync(id);
            if (station == null)
            {
                return NotFound(ApiResponse<StationDto>.Failure(
                    "STATION_NOT_FOUND", 
                    "Station not found"));
            }

            var stationDto = new StationDto
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Latitude = station.Latitude,
                Longitude = station.Longitude,
                Status = station.Status,
                Chargers = station.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = station.Hours,
                Contact = new StationContactDto
                {
                    Phone = station.Contact.Phone,
                    Email = station.Contact.Email,
                    SocialLinks = station.Contact.SocialLinks
                },
                Images = station.Images,
                Amenities = station.Amenities,
                BrandVisibility = station.BrandVisibility,
                CreatedById = station.CreatedById,
                CreatedAt = station.CreatedAt,
                UpdatedAt = station.UpdatedAt
            };

            return Ok(ApiResponse<StationDto>.Success(stationDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting station {StationId}", id);
            return StatusCode(500, ApiResponse<StationDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving the station"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<StationDto>>> CreateStation([FromBody] CreateStationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StationDto>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponse<StationDto>.Failure(
                    "AUTH_REQUIRED", 
                    "Authentication required"));
            }

            var station = await _stationService.CreateStationAsync(request, userId);

            var stationDto = new StationDto
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Latitude = station.Latitude,
                Longitude = station.Longitude,
                Status = station.Status,
                Chargers = station.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = station.Hours,
                Contact = new StationContactDto
                {
                    Phone = station.Contact.Phone,
                    Email = station.Contact.Email,
                    SocialLinks = station.Contact.SocialLinks
                },
                Images = station.Images,
                Amenities = station.Amenities,
                BrandVisibility = station.BrandVisibility,
                CreatedById = station.CreatedById,
                CreatedAt = station.CreatedAt,
                UpdatedAt = station.UpdatedAt
            };

            return CreatedAtAction(nameof(GetStation), new { id = station.Id }, 
                ApiResponse<StationDto>.Success(stationDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating station");
            return StatusCode(500, ApiResponse<StationDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while creating the station"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<StationDto>>> UpdateStation(string id, [FromBody] UpdateStationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StationDto>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            var station = await _stationService.UpdateStationAsync(id, request);
            if (station == null)
            {
                return NotFound(ApiResponse<StationDto>.Failure(
                    "STATION_NOT_FOUND", 
                    "Station not found"));
            }

            var stationDto = new StationDto
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Latitude = station.Latitude,
                Longitude = station.Longitude,
                Status = station.Status,
                Chargers = station.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = station.Hours,
                Contact = new StationContactDto
                {
                    Phone = station.Contact.Phone,
                    Email = station.Contact.Email,
                    SocialLinks = station.Contact.SocialLinks
                },
                Images = station.Images,
                Amenities = station.Amenities,
                BrandVisibility = station.BrandVisibility,
                CreatedById = station.CreatedById,
                CreatedAt = station.CreatedAt,
                UpdatedAt = station.UpdatedAt
            };

            return Ok(ApiResponse<StationDto>.Success(stationDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating station {StationId}", id);
            return StatusCode(500, ApiResponse<StationDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while updating the station"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteStation(string id)
    {
        try
        {
            var success = await _stationService.DeleteStationAsync(id);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "STATION_NOT_FOUND", 
                    "Station not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "Station deleted successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting station {StationId}", id);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while deleting the station"));
        }
    }

    [HttpPut("{id}/chargers/{chargerId}/status")]
    public async Task<ActionResult<ApiResponse<StationDto>>> UpdateChargerStatus(
        string id, 
        string chargerId, 
        [FromBody] UpdateChargerStatusRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StationDto>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            // Set the charger ID from route parameter
            request.ChargerId = chargerId;

            var station = await _stationService.UpdateChargerStatusAsync(id, request);
            if (station == null)
            {
                return NotFound(ApiResponse<StationDto>.Failure(
                    "STATION_OR_CHARGER_NOT_FOUND", 
                    "Station or charger not found"));
            }

            var stationDto = new StationDto
            {
                Id = station.Id,
                Name = station.Name,
                Address = station.Address,
                Latitude = station.Latitude,
                Longitude = station.Longitude,
                Status = station.Status,
                Chargers = station.Chargers.Select(c => new ChargerDto
                {
                    Id = c.Id,
                    Type = c.Type,
                    PowerKW = c.PowerKW,
                    Status = c.Status,
                    ConnectorType = c.ConnectorType,
                    LastMaintenance = c.LastMaintenance
                }).ToList(),
                Hours = station.Hours,
                Contact = new StationContactDto
                {
                    Phone = station.Contact.Phone,
                    Email = station.Contact.Email,
                    SocialLinks = station.Contact.SocialLinks
                },
                Images = station.Images,
                Amenities = station.Amenities,
                BrandVisibility = station.BrandVisibility,
                CreatedById = station.CreatedById,
                CreatedAt = station.CreatedAt,
                UpdatedAt = station.UpdatedAt
            };

            return Ok(ApiResponse<StationDto>.Success(stationDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating charger status - Station: {StationId}, Charger: {ChargerId}", id, chargerId);
            return StatusCode(500, ApiResponse<StationDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while updating charger status"));
        }
    }

    [HttpGet("nearby")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> GetNearbyStations(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusKm = 10)
    {
        try
        {
            var stations = await _stationService.GetStationsWithinRadiusAsync(latitude, longitude, radiusKm);
            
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
            _logger.LogError(ex, "Error getting nearby stations");
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving nearby stations"));
        }
    }

    [HttpGet("status-summary")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, int>>>> GetStationStatusSummary()
    {
        try
        {
            var summary = await _stationService.GetStationStatusSummaryAsync();
            return Ok(ApiResponse<Dictionary<string, int>>.Success(summary));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting station status summary");
            return StatusCode(500, ApiResponse<Dictionary<string, int>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving status summary"));
        }
    }

    [HttpGet("brand/{brand}")]
    public async Task<ActionResult<ApiResponse<List<StationDto>>>> GetStationsByBrand(string brand)
    {
        try
        {
            var stations = await _stationService.GetStationsByBrandAsync(brand);
            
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
            _logger.LogError(ex, "Error getting stations by brand {Brand}", brand);
            return StatusCode(500, ApiResponse<List<StationDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving stations by brand"));
        }
    }
}