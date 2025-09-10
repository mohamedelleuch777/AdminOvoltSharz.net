using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.Models;

namespace AdminPanel.Services;

public class LocationService : ILocationService
{
    private readonly AdminPanelDbContext _context;
    private readonly ILogger<LocationService> _logger;
    private const double EarthRadiusKm = 6371.0;

    public LocationService(AdminPanelDbContext context, ILogger<LocationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Station>> FindNearbyStationsAsync(double latitude, double longitude, double radiusKm, List<string>? brands = null)
    {
        var stations = await _context.Stations.ToListAsync();
        
        var nearbyStations = stations.Where(s =>
        {
            var distance = CalculateDistance(latitude, longitude, s.Latitude, s.Longitude);
            var isWithinRadius = distance <= radiusKm;
            var matchesBrand = brands == null || !brands.Any() || brands.Any(brand => s.BrandVisibility.Contains(brand));
            return isWithinRadius && matchesBrand;
        }).ToList();

        return nearbyStations;
    }

    public async Task<List<StationWithDistance>> FindStationsWithDistanceAsync(double latitude, double longitude, double maxDistanceKm)
    {
        var stations = await _context.Stations.ToListAsync();
        
        var stationsWithDistance = stations
            .Select(s => new
            {
                Station = s,
                Distance = CalculateDistance(latitude, longitude, s.Latitude, s.Longitude)
            })
            .Where(x => x.Distance <= maxDistanceKm)
            .OrderBy(x => x.Distance)
            .Select(x => new StationWithDistance
            {
                Station = x.Station,
                DistanceKm = Math.Round(x.Distance, 2),
                DrivingTimeMinutes = Math.Round(x.Distance / 60.0 * 60, 0), // Rough estimate: 60 km/h average
                AvailableConnectors = x.Station.Chargers
                    .Where(c => c.Status == "available")
                    .Select(c => c.ConnectorType)
                    .Distinct()
                    .ToList(),
                AvailableChargers = x.Station.Chargers.Count(c => c.Status == "available")
            })
            .ToList();

        return stationsWithDistance;
    }

    public async Task<RouteOptimizationResult> OptimizeRouteAsync(RouteOptimizationRequest request)
    {
        try
        {
            var totalDistance = CalculateDistance(
                request.StartPoint.Latitude, request.StartPoint.Longitude,
                request.EndPoint.Latitude, request.EndPoint.Longitude);

            // Simple route optimization - in production, you'd use more sophisticated algorithms
            var currentRange = (request.CurrentBatteryPercent / 100.0) * request.VehicleRangeKm;
            var stops = new List<RouteStop>();
            
            if (totalDistance <= currentRange)
            {
                // No charging stops needed
                return new RouteOptimizationResult
                {
                    OptimalStops = stops,
                    TotalDistance = totalDistance,
                    EstimatedTravelTime = totalDistance / 80.0 * 60, // 80 km/h average
                    TotalChargingTime = 0,
                    RouteViable = true
                };
            }

            // Find charging stations along the route
            var routePoints = new List<Coordinate> { request.StartPoint, request.EndPoint };
            var stationsAlongRoute = await FindStationsAlongRouteAsync(routePoints);
            
            // Filter stations based on requirements
            var suitableStations = stationsAlongRoute.Where(s =>
                (!request.FastChargingOnly || s.Chargers.Any(c => c.PowerKW >= 50)) &&
                (request.RequiredConnectorTypes.Count == 0 || 
                 s.Chargers.Any(c => request.RequiredConnectorTypes.Contains(c.ConnectorType))) &&
                (request.PreferredBrands.Count == 0 || 
                 request.PreferredBrands.Any(brand => s.BrandVisibility.Contains(brand)))
            ).ToList();

            if (!suitableStations.Any())
            {
                return new RouteOptimizationResult
                {
                    RouteViable = false,
                    Warnings = new List<string> { "No suitable charging stations found along the route" }
                };
            }

            // Simple optimization: find the best station roughly halfway
            var midLat = (request.StartPoint.Latitude + request.EndPoint.Latitude) / 2;
            var midLon = (request.StartPoint.Longitude + request.EndPoint.Longitude) / 2;
            
            var bestStation = suitableStations
                .OrderBy(s => CalculateDistance(midLat, midLon, s.Latitude, s.Longitude))
                .First();

            var recommendedCharger = bestStation.Chargers
                .Where(c => c.Status == "available")
                .OrderByDescending(c => c.PowerKW)
                .First();

            var distanceToStation = CalculateDistance(
                request.StartPoint.Latitude, request.StartPoint.Longitude,
                bestStation.Latitude, bestStation.Longitude);

            var distanceFromStation = CalculateDistance(
                bestStation.Latitude, bestStation.Longitude,
                request.EndPoint.Latitude, request.EndPoint.Longitude);

            var arrivalBattery = request.CurrentBatteryPercent - (distanceToStation / request.VehicleRangeKm * 100);
            var chargingTime = Math.Max(0, (80 - arrivalBattery) / 100 * request.VehicleRangeKm / recommendedCharger.PowerKW * 60); // Rough calculation

            stops.Add(new RouteStop
            {
                Station = bestStation,
                ArrivalBatteryPercent = Math.Round(arrivalBattery, 1),
                DepartureBatteryPercent = 80, // Charge to 80%
                ChargingTimeMinutes = Math.Round(chargingTime, 0),
                RecommendedCharger = recommendedCharger,
                DistanceFromPrevious = distanceToStation,
                Order = 1
            });

            return new RouteOptimizationResult
            {
                OptimalStops = stops,
                TotalDistance = totalDistance,
                EstimatedTravelTime = totalDistance / 80.0 * 60, // 80 km/h average
                TotalChargingTime = chargingTime,
                RouteViable = true,
                Warnings = arrivalBattery < 10 ? new List<string> { "Low battery upon arrival at charging station" } : new List<string>()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing route");
            return new RouteOptimizationResult
            {
                RouteViable = false,
                Warnings = new List<string> { "Error calculating optimal route" }
            };
        }
    }

    public async Task<List<Station>> FindStationsAlongRouteAsync(List<Coordinate> routePoints, double corridorWidthKm = 5.0)
    {
        var stations = await _context.Stations.ToListAsync();
        var stationsAlongRoute = new List<Station>();

        for (int i = 0; i < routePoints.Count - 1; i++)
        {
            var point1 = routePoints[i];
            var point2 = routePoints[i + 1];

            // Find stations within corridor
            var nearbyStations = stations.Where(s =>
                IsPointNearLine(s.Latitude, s.Longitude, 
                              point1.Latitude, point1.Longitude, 
                              point2.Latitude, point2.Longitude, 
                              corridorWidthKm)
            );

            stationsAlongRoute.AddRange(nearbyStations);
        }

        return stationsAlongRoute.Distinct().ToList();
    }

    public async Task<LocationAnalytics> GetLocationAnalyticsAsync(string regionId)
    {
        // In a real implementation, regionId would be used to filter by geographical region
        var stations = await _context.Stations.ToListAsync();
        
        if (!stations.Any())
        {
            return new LocationAnalytics { RegionId = regionId };
        }

        var totalStations = stations.Count;
        var stationsByStatus = stations.GroupBy(s => s.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        var allChargers = stations.SelectMany(s => s.Chargers).ToList();
        var chargersByType = allChargers.GroupBy(c => c.Type)
            .ToDictionary(g => g.Key, g => g.Count());

        // Calculate average distance between stations
        var distances = new List<double>();
        for (int i = 0; i < stations.Count; i++)
        {
            for (int j = i + 1; j < stations.Count; j++)
            {
                distances.Add(CalculateDistance(
                    stations[i].Latitude, stations[i].Longitude,
                    stations[j].Latitude, stations[j].Longitude));
            }
        }

        var averageDistance = distances.Any() ? distances.Average() : 0;

        // Generate mock coverage gaps and high demand areas
        var coverageGaps = GenerateMockCoverageGaps(stations);
        var highDemandAreas = GenerateMockHighDemandAreas(stations);

        return new LocationAnalytics
        {
            RegionId = regionId,
            TotalStations = totalStations,
            AverageStationDistance = Math.Round(averageDistance, 2),
            StationsByStatus = stationsByStatus,
            ChargersByType = chargersByType,
            CoverageGaps = coverageGaps,
            PopulationCovered = CalculatePopulationCoverage(stations),
            HighDemandAreas = highDemandAreas
        };
    }

    public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Haversine formula for calculating distance between two points on Earth
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    public async Task<List<Station>> FindOptimalStationLocationsAsync(List<DemandPoint> demandPoints, int maxStations)
    {
        // Simplified optimal location algorithm
        // In production, you'd use more sophisticated algorithms like k-means clustering or facility location optimization
        
        var existingStations = await _context.Stations.ToListAsync();
        var optimalLocations = new List<Station>();

        // Group demand points by geographic clusters
        var clusters = PerformSimpleClustering(demandPoints, maxStations);

        foreach (var cluster in clusters)
        {
            var centerLat = cluster.Average(p => p.Location.Latitude);
            var centerLon = cluster.Average(p => p.Location.Longitude);
            var totalDemand = cluster.Sum(p => p.DemandScore);

            // Check if there's already a station nearby
            var nearbyStation = existingStations.FirstOrDefault(s =>
                CalculateDistance(s.Latitude, s.Longitude, centerLat, centerLon) < 5); // Within 5km

            if (nearbyStation == null)
            {
                // Create a conceptual optimal station location
                optimalLocations.Add(new Station
                {
                    Name = $"Optimal Location {optimalLocations.Count + 1}",
                    Address = $"Lat: {centerLat:F4}, Lon: {centerLon:F4}",
                    Latitude = centerLat,
                    Longitude = centerLon,
                    Status = "proposed"
                });
            }
        }

        return optimalLocations;
    }

    public async Task<GeofenceResult> CheckGeofenceAsync(double latitude, double longitude, List<Geofence> geofences)
    {
        var matches = new List<GeofenceMatch>();

        foreach (var geofence in geofences)
        {
            var match = new GeofenceMatch { Geofence = geofence };

            if (geofence.Type == GeofenceType.Circle && geofence.Center != null && geofence.RadiusKm.HasValue)
            {
                var distance = CalculateDistance(latitude, longitude, 
                    geofence.Center.Latitude, geofence.Center.Longitude);
                
                match.IsInside = distance <= geofence.RadiusKm.Value;
                match.DistanceFromEdge = Math.Abs(distance - geofence.RadiusKm.Value);
            }
            else if (geofence.Type == GeofenceType.Polygon && geofence.Boundary.Count >= 3)
            {
                // Simple point-in-polygon check (ray casting algorithm)
                match.IsInside = IsPointInPolygon(latitude, longitude, geofence.Boundary);
                match.DistanceFromEdge = 0; // Simplified - would need more complex calculation
            }

            matches.Add(match);
        }

        return new GeofenceResult
        {
            Matches = matches,
            IsInsideAnyGeofence = matches.Any(m => m.IsInside)
        };
    }

    #region Private Helper Methods

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    private static bool IsPointNearLine(double px, double py, double x1, double y1, double x2, double y2, double thresholdKm)
    {
        // Calculate distance from point to line segment
        var A = px - x1;
        var B = py - y1;
        var C = x2 - x1;
        var D = y2 - y1;

        var dot = A * C + B * D;
        var lenSq = C * C + D * D;
        var param = lenSq != 0 ? dot / lenSq : -1;

        double xx, yy;

        if (param < 0)
        {
            xx = x1;
            yy = y1;
        }
        else if (param > 1)
        {
            xx = x2;
            yy = y2;
        }
        else
        {
            xx = x1 + param * C;
            yy = y1 + param * D;
        }

        var dx = px - xx;
        var dy = py - yy;
        var distance = Math.Sqrt(dx * dx + dy * dy) * 111.0; // Rough conversion to km

        return distance <= thresholdKm;
    }

    private static List<CoverageGap> GenerateMockCoverageGaps(List<Station> stations)
    {
        // In a real implementation, this would analyze actual coverage gaps
        var gaps = new List<CoverageGap>();

        if (stations.Count < 5)
        {
            gaps.Add(new CoverageGap
            {
                Center = new Coordinate { Latitude = 40.7128, Longitude = -74.0060, Name = "NYC Area" },
                RadiusKm = 15,
                EstimatedDemand = 500,
                Priority = "high"
            });
        }

        return gaps;
    }

    private static List<HighDemandArea> GenerateMockHighDemandAreas(List<Station> stations)
    {
        var areas = new List<HighDemandArea>();

        // Mock high demand areas based on station density
        if (stations.Any())
        {
            var centerLat = stations.Average(s => s.Latitude);
            var centerLon = stations.Average(s => s.Longitude);

            areas.Add(new HighDemandArea
            {
                Center = new Coordinate { Latitude = centerLat, Longitude = centerLon },
                RadiusKm = 10,
                DailyTrafficEstimate = 1200,
                DemandFactors = new List<string> { "shopping_center", "business_district" }
            });
        }

        return areas;
    }

    private static double CalculatePopulationCoverage(List<Station> stations)
    {
        // Mock calculation - in reality, this would use census data
        return stations.Count * 15000.0 / 100000.0 * 100; // Assume each station covers 15k people
    }

    private static List<List<DemandPoint>> PerformSimpleClustering(List<DemandPoint> points, int numClusters)
    {
        // Simple clustering - in production, use k-means or other clustering algorithms
        var clusters = new List<List<DemandPoint>>();
        var pointsPerCluster = Math.Max(1, points.Count / numClusters);

        for (int i = 0; i < numClusters && i * pointsPerCluster < points.Count; i++)
        {
            var cluster = points
                .Skip(i * pointsPerCluster)
                .Take(pointsPerCluster)
                .ToList();
            clusters.Add(cluster);
        }

        return clusters;
    }

    private static bool IsPointInPolygon(double latitude, double longitude, List<Coordinate> polygon)
    {
        // Ray casting algorithm
        bool inside = false;
        int j = polygon.Count - 1;

        for (int i = 0; i < polygon.Count; i++)
        {
            var xi = polygon[i].Longitude;
            var yi = polygon[i].Latitude;
            var xj = polygon[j].Longitude;
            var yj = polygon[j].Latitude;

            if (((yi > latitude) != (yj > latitude)) &&
                (longitude < (xj - xi) * (latitude - yi) / (yj - yi) + xi))
            {
                inside = !inside;
            }
            j = i;
        }

        return inside;
    }

    #endregion
}