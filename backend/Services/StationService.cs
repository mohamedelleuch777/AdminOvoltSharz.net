using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.Models;
using AdminPanel.DTOs;

namespace AdminPanel.Services;

public class StationService : IStationService
{
    private readonly AdminPanelDbContext _context;
    private readonly ILogger<StationService> _logger;

    public StationService(AdminPanelDbContext context, ILogger<StationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(List<Station> stations, int total)> GetStationsAsync(StationSearchRequest request)
    {
        var query = _context.Stations.AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.ToLower();
            query = query.Where(s => 
                s.Name.ToLower().Contains(searchTerm) || 
                s.Address.ToLower().Contains(searchTerm));
        }

        // Apply status filter
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(s => s.Status == request.Status);
        }

        // Apply brand visibility filter
        if (request.BrandVisibility != null && request.BrandVisibility.Any())
        {
            query = query.Where(s => request.BrandVisibility.Any(brand => s.BrandVisibility.Contains(brand)));
        }

        // Apply location filter
        if (request.Latitude.HasValue && request.Longitude.HasValue && request.RadiusKm.HasValue)
        {
            var lat = request.Latitude.Value;
            var lng = request.Longitude.Value;
            var radius = request.RadiusKm.Value;
            
            // Simple distance calculation (for more accurate results, consider using spatial data types)
            query = query.Where(s => 
                Math.Abs(s.Latitude - lat) <= radius / 111.0 && 
                Math.Abs(s.Longitude - lng) <= radius / (111.0 * Math.Cos(lat * Math.PI / 180)));
        }

        var total = await query.CountAsync();

        // Apply sorting
        query = request.SortBy.ToLower() switch
        {
            "name" => request.SortOrder.ToLower() == "desc" ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name),
            "status" => request.SortOrder.ToLower() == "desc" ? query.OrderByDescending(s => s.Status) : query.OrderBy(s => s.Status),
            "createdat" => request.SortOrder.ToLower() == "desc" ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
            _ => query.OrderBy(s => s.Name)
        };

        // Apply pagination
        var stations = await query
            .Skip((request.Page - 1) * request.PerPage)
            .Take(request.PerPage)
            .ToListAsync();

        return (stations, total);
    }

    public async Task<Station?> GetStationByIdAsync(string id)
    {
        return await _context.Stations.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Station> CreateStationAsync(CreateStationRequest request, string createdById)
    {
        var station = new Station
        {
            Name = request.Name,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Status = request.Status,
            Hours = request.Hours,
            Images = request.Images,
            Amenities = request.Amenities,
            BrandVisibility = request.BrandVisibility,
            CreatedById = createdById,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Map chargers
        station.Chargers = request.Chargers.Select(c => new Charger
        {
            Type = c.Type,
            PowerKW = c.PowerKW,
            Status = c.Status,
            ConnectorType = c.ConnectorType,
            LastMaintenance = c.LastMaintenance
        }).ToList();

        // Map contact
        if (request.Contact != null)
        {
            station.Contact = new StationContact
            {
                Phone = request.Contact.Phone ?? string.Empty,
                Email = request.Contact.Email ?? string.Empty,
                SocialLinks = request.Contact.SocialLinks
            };
        }

        _context.Stations.Add(station);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Station created with ID: {StationId} by user: {UserId}", station.Id, createdById);
        return station;
    }

    public async Task<Station?> UpdateStationAsync(string id, UpdateStationRequest request)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == id);
        if (station == null) return null;

        // Update fields only if provided
        if (!string.IsNullOrEmpty(request.Name))
            station.Name = request.Name;
        
        if (!string.IsNullOrEmpty(request.Address))
            station.Address = request.Address;
        
        if (request.Latitude.HasValue)
            station.Latitude = request.Latitude.Value;
        
        if (request.Longitude.HasValue)
            station.Longitude = request.Longitude.Value;
        
        if (!string.IsNullOrEmpty(request.Status))
            station.Status = request.Status;

        if (request.Hours != null)
            station.Hours = request.Hours;

        if (request.Images != null)
            station.Images = request.Images;

        if (request.Amenities != null)
            station.Amenities = request.Amenities;

        if (request.BrandVisibility != null)
            station.BrandVisibility = request.BrandVisibility;

        if (request.Chargers != null)
        {
            station.Chargers = request.Chargers.Select(c => new Charger
            {
                Type = c.Type,
                PowerKW = c.PowerKW,
                Status = c.Status,
                ConnectorType = c.ConnectorType,
                LastMaintenance = c.LastMaintenance
            }).ToList();
        }

        if (request.Contact != null)
        {
            station.Contact = new StationContact
            {
                Phone = request.Contact.Phone ?? string.Empty,
                Email = request.Contact.Email ?? string.Empty,
                SocialLinks = request.Contact.SocialLinks
            };
        }

        station.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Station updated with ID: {StationId}", station.Id);
        return station;
    }

    public async Task<bool> DeleteStationAsync(string id)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == id);
        if (station == null) return false;

        _context.Stations.Remove(station);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Station deleted with ID: {StationId}", id);
        return true;
    }

    public async Task<Station?> UpdateChargerStatusAsync(string stationId, UpdateChargerStatusRequest request)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null) return null;

        var charger = station.Chargers.FirstOrDefault(c => c.Id == request.ChargerId);
        if (charger == null) return null;

        charger.Status = request.Status;
        if (request.LastMaintenance.HasValue)
        {
            charger.LastMaintenance = request.LastMaintenance;
        }

        station.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Charger status updated - Station: {StationId}, Charger: {ChargerId}, Status: {Status}", 
            stationId, request.ChargerId, request.Status);
        
        return station;
    }

    public async Task<List<Station>> GetStationsWithinRadiusAsync(double latitude, double longitude, double radiusKm)
    {
        // Simple distance calculation (for production, consider using spatial data types)
        return await _context.Stations
            .Where(s => 
                Math.Abs(s.Latitude - latitude) <= radiusKm / 111.0 && 
                Math.Abs(s.Longitude - longitude) <= radiusKm / (111.0 * Math.Cos(latitude * Math.PI / 180)))
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetStationStatusSummaryAsync()
    {
        return await _context.Stations
            .GroupBy(s => s.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }

    public async Task<List<Station>> GetStationsByBrandAsync(string brand)
    {
        return await _context.Stations
            .Where(s => s.BrandVisibility.Contains(brand))
            .ToListAsync();
    }
}