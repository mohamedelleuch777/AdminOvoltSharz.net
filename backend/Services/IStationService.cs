using AdminPanel.Models;
using AdminPanel.DTOs;

namespace AdminPanel.Services;

public interface IStationService
{
    Task<(List<Station> stations, int total)> GetStationsAsync(StationSearchRequest request);
    Task<Station?> GetStationByIdAsync(string id);
    Task<Station> CreateStationAsync(CreateStationRequest request, string createdById);
    Task<Station?> UpdateStationAsync(string id, UpdateStationRequest request);
    Task<bool> DeleteStationAsync(string id);
    Task<Station?> UpdateChargerStatusAsync(string stationId, UpdateChargerStatusRequest request);
    Task<List<Station>> GetStationsWithinRadiusAsync(double latitude, double longitude, double radiusKm);
    Task<Dictionary<string, int>> GetStationStatusSummaryAsync();
    Task<List<Station>> GetStationsByBrandAsync(string brand);
}