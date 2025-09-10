using AdminPanel.Models;

namespace AdminPanel.Services;

public interface ILocationService
{
    Task<List<Station>> FindNearbyStationsAsync(double latitude, double longitude, double radiusKm, List<string>? brands = null);
    Task<List<StationWithDistance>> FindStationsWithDistanceAsync(double latitude, double longitude, double maxDistanceKm);
    Task<RouteOptimizationResult> OptimizeRouteAsync(RouteOptimizationRequest request);
    Task<List<Station>> FindStationsAlongRouteAsync(List<Coordinate> routePoints, double corridorWidthKm = 5.0);
    Task<LocationAnalytics> GetLocationAnalyticsAsync(string regionId);
    double CalculateDistance(double lat1, double lon1, double lat2, double lon2);
    Task<List<Station>> FindOptimalStationLocationsAsync(List<DemandPoint> demandPoints, int maxStations);
    Task<GeofenceResult> CheckGeofenceAsync(double latitude, double longitude, List<Geofence> geofences);
}

public class StationWithDistance
{
    public Station Station { get; set; } = new();
    public double DistanceKm { get; set; }
    public double DrivingTimeMinutes { get; set; }
    public List<string> AvailableConnectors { get; set; } = new();
    public int AvailableChargers { get; set; }
}

public class RouteOptimizationRequest
{
    public Coordinate StartPoint { get; set; } = new();
    public Coordinate EndPoint { get; set; } = new();
    public double VehicleRangeKm { get; set; }
    public double CurrentBatteryPercent { get; set; }
    public List<string> RequiredConnectorTypes { get; set; } = new();
    public List<string> PreferredBrands { get; set; } = new();
    public bool FastChargingOnly { get; set; }
}

public class RouteOptimizationResult
{
    public List<RouteStop> OptimalStops { get; set; } = new();
    public double TotalDistance { get; set; }
    public double EstimatedTravelTime { get; set; }
    public double TotalChargingTime { get; set; }
    public List<string> Warnings { get; set; } = new();
    public bool RouteViable { get; set; }
}

public class RouteStop
{
    public Station Station { get; set; } = new();
    public double ArrivalBatteryPercent { get; set; }
    public double DepartureBatteryPercent { get; set; }
    public double ChargingTimeMinutes { get; set; }
    public Charger RecommendedCharger { get; set; } = new();
    public double DistanceFromPrevious { get; set; }
    public int Order { get; set; }
}

public class Coordinate
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Name { get; set; }
}

public class LocationAnalytics
{
    public string RegionId { get; set; } = string.Empty;
    public int TotalStations { get; set; }
    public double AverageStationDistance { get; set; }
    public Dictionary<string, int> StationsByStatus { get; set; } = new();
    public Dictionary<string, int> ChargersByType { get; set; } = new();
    public List<CoverageGap> CoverageGaps { get; set; } = new();
    public double PopulationCovered { get; set; }
    public List<HighDemandArea> HighDemandAreas { get; set; } = new();
}

public class CoverageGap
{
    public Coordinate Center { get; set; } = new();
    public double RadiusKm { get; set; }
    public int EstimatedDemand { get; set; }
    public string Priority { get; set; } = string.Empty; // high, medium, low
}

public class HighDemandArea
{
    public Coordinate Center { get; set; } = new();
    public double RadiusKm { get; set; }
    public int DailyTrafficEstimate { get; set; }
    public List<string> DemandFactors { get; set; } = new(); // shopping_center, highway_junction, etc.
}

public class DemandPoint
{
    public Coordinate Location { get; set; } = new();
    public double DemandScore { get; set; }
    public string DemandType { get; set; } = string.Empty; // residential, commercial, highway
    public Dictionary<string, object> Properties { get; set; } = new();
}

public class Geofence
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public GeofenceType Type { get; set; }
    public List<Coordinate> Boundary { get; set; } = new(); // For polygon geofences
    public Coordinate? Center { get; set; } // For circular geofences
    public double? RadiusKm { get; set; } // For circular geofences
    public Dictionary<string, object> Properties { get; set; } = new();
}

public class GeofenceResult
{
    public List<GeofenceMatch> Matches { get; set; } = new();
    public bool IsInsideAnyGeofence { get; set; }
}

public class GeofenceMatch
{
    public Geofence Geofence { get; set; } = new();
    public double DistanceFromEdge { get; set; }
    public bool IsInside { get; set; }
}

public enum GeofenceType
{
    Circle,
    Polygon
}