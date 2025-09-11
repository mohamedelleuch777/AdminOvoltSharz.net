using AdminPanel.DTOs;
using AdminPanel.Models;
using AdminPanel.Data;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Services
{
    public interface IChargingSessionService
    {
        Task<ApiResponse<PaginatedResult<ChargingSessionDto>>> GetSessionsAsync(ChargingSessionSearchRequest request);
        Task<ApiResponse<ChargingSessionDto>> GetSessionByIdAsync(string sessionId);
        Task<ApiResponse<ChargingSessionDto>> CreateSessionAsync(CreateChargingSessionRequest request);
        Task<ApiResponse<ChargingSessionDto>> UpdateSessionAsync(string sessionId, UpdateChargingSessionRequest request);
        Task<ApiResponse<bool>> DeleteSessionAsync(string sessionId);
        Task<ApiResponse<List<ActiveSessionDto>>> GetActiveSessionsAsync();
        Task<ApiResponse<ChargingSessionStatsDto>> GetSessionStatsAsync(DateTime? from = null, DateTime? to = null);
        Task<ApiResponse<List<SessionHistoryDto>>> GetSessionHistoryAsync(string? userId = null, int limit = 50);
        Task<ApiResponse<bool>> UpdateRealtimeDataAsync(SessionRealtimeUpdateRequest request);
        Task<ApiResponse<ChargingSessionRealtimeDto>> GetRealtimeDataAsync(string sessionId);
        Task<ApiResponse<bool>> EndSessionAsync(string sessionId, UpdateChargingSessionRequest request);
    }

    public class ChargingSessionService : IChargingSessionService
    {
        private readonly AdminPanelDbContext _context;
        private readonly ILogger<ChargingSessionService> _logger;

        public ChargingSessionService(AdminPanelDbContext context, ILogger<ChargingSessionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<PaginatedResult<ChargingSessionDto>>> GetSessionsAsync(ChargingSessionSearchRequest request)
        {
            try
            {
                var query = _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(request.Search))
                {
                    var searchLower = request.Search.ToLower();
                    query = query.Where(s => 
                        s.Station.Name.ToLower().Contains(searchLower) ||
                        s.ChargerId.ToLower().Contains(searchLower) ||
                        s.User.Name.ToLower().Contains(searchLower) ||
                        s.User.Email.ToLower().Contains(searchLower) ||
                        s.Id.ToLower().Contains(searchLower));
                }

                if (!string.IsNullOrEmpty(request.Status))
                {
                    query = query.Where(s => s.Status == request.Status);
                }

                if (!string.IsNullOrEmpty(request.StationId))
                {
                    query = query.Where(s => s.StationId == request.StationId);
                }

                if (!string.IsNullOrEmpty(request.UserId))
                {
                    query = query.Where(s => s.UserId == request.UserId);
                }

                if (!string.IsNullOrEmpty(request.BrandCode))
                {
                    query = query.Where(s => s.BrandCode == request.BrandCode);
                }

                if (request.StartDateFrom.HasValue)
                {
                    query = query.Where(s => s.StartTime >= request.StartDateFrom.Value);
                }

                if (request.StartDateTo.HasValue)
                {
                    query = query.Where(s => s.StartTime <= request.StartDateTo.Value);
                }

                // Apply sorting
                query = request.SortBy.ToLower() switch
                {
                    "starttime" => request.SortOrder == "asc" 
                        ? query.OrderBy(s => s.StartTime) 
                        : query.OrderByDescending(s => s.StartTime),
                    "endtime" => request.SortOrder == "asc" 
                        ? query.OrderBy(s => s.EndTime) 
                        : query.OrderByDescending(s => s.EndTime),
                    "energyconsumed" => request.SortOrder == "asc" 
                        ? query.OrderBy(s => s.EnergyConsumed) 
                        : query.OrderByDescending(s => s.EnergyConsumed),
                    "totalcost" => request.SortOrder == "asc" 
                        ? query.OrderBy(s => s.TotalCost) 
                        : query.OrderByDescending(s => s.TotalCost),
                    "status" => request.SortOrder == "asc" 
                        ? query.OrderBy(s => s.Status) 
                        : query.OrderByDescending(s => s.Status),
                    _ => query.OrderByDescending(s => s.StartTime)
                };

                var totalCount = await query.CountAsync();
                var sessions = await query
                    .Skip((request.Page - 1) * request.PerPage)
                    .Take(request.PerPage)
                    .ToListAsync();

                var sessionDtos = sessions.Select(MapToChargingSessionDto).ToList();

                var result = new PaginatedResult<ChargingSessionDto>
                {
                    Items = sessionDtos,
                    TotalCount = totalCount,
                    Page = request.Page,
                    PerPage = request.PerPage,
                    TotalPages = (int)Math.Ceiling((double)totalCount / request.PerPage)
                };

                return ApiResponse<PaginatedResult<ChargingSessionDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting charging sessions");
                return ApiResponse<PaginatedResult<ChargingSessionDto>>.Failure("GET_SESSIONS_ERROR", "Failed to retrieve charging sessions");
            }
        }

        public async Task<ApiResponse<ChargingSessionDto>> GetSessionByIdAsync(string sessionId)
        {
            try
            {
                var session = await _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == sessionId);

                if (session == null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                var sessionDto = MapToChargingSessionDto(session);
                return ApiResponse<ChargingSessionDto>.Success(sessionDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting charging session {SessionId}", sessionId);
                return ApiResponse<ChargingSessionDto>.Failure("SESSION_RETRIEVE_ERROR", "Failed to retrieve charging session");
            }
        }

        public async Task<ApiResponse<ChargingSessionDto>> CreateSessionAsync(CreateChargingSessionRequest request)
        {
            try
            {
                // Verify station and charger exist
                var station = await _context.Stations.FindAsync(request.StationId);
                if (station == null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("STATION_NOT_FOUND", "Station not found");
                }

                var charger = station.Chargers.FirstOrDefault(c => c.Id == request.ChargerId);
                if (charger == null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("CHARGER_NOT_FOUND", "Charger not found");
                }

                // Verify user exists
                var user = await _context.Users.FindAsync(request.UserId);
                if (user == null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("USER_NOT_FOUND", "User not found");
                }

                // Check if charger is available
                var activeSession = await _context.ChargingSessions
                    .FirstOrDefaultAsync(s => s.ChargerId == request.ChargerId && 
                                             (s.Status == "active" || s.Status == "starting"));

                if (activeSession != null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("CHARGER_BUSY", "Charger is currently in use");
                }

                var session = new ChargingSession
                {
                    Id = Guid.NewGuid().ToString(),
                    StationId = request.StationId,
                    ChargerId = request.ChargerId,
                    ChargerType = charger.Type,
                    ConnectorType = charger.ConnectorType,
                    PowerKW = charger.PowerKW,
                    UserId = request.UserId,
                    UserCardId = request.UserCardId,
                    StartTime = request.StartTime,
                    MaxChargingAmount = request.MaxChargingAmount,
                    MaxChargingTime = request.MaxChargingTime,
                    BrandCode = request.BrandCode,
                    Status = "starting",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ChargingSessions.Add(session);
                await _context.SaveChangesAsync();

                // Fetch the session with related data
                var createdSession = await _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .FirstAsync(s => s.Id == session.Id);

                var sessionDto = MapToChargingSessionDto(createdSession);
                return ApiResponse<ChargingSessionDto>.Success(sessionDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating charging session");
                return ApiResponse<ChargingSessionDto>.Failure("SESSION_CREATE_ERROR", "Failed to create charging session");
            }
        }

        public async Task<ApiResponse<ChargingSessionDto>> UpdateSessionAsync(string sessionId, UpdateChargingSessionRequest request)
        {
            try
            {
                var session = await _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == sessionId);

                if (session == null)
                {
                    return ApiResponse<ChargingSessionDto>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                // Update session properties
                if (request.EndTime.HasValue)
                    session.EndTime = request.EndTime.Value;

                if (request.EnergyConsumed.HasValue)
                    session.EnergyConsumed = request.EnergyConsumed.Value;

                if (request.TotalCost.HasValue)
                    session.TotalCost = request.TotalCost.Value;

                if (!string.IsNullOrEmpty(request.Status))
                    session.Status = request.Status;

                if (!string.IsNullOrEmpty(request.FailureReason))
                    session.FailureReason = request.FailureReason;

                if (request.SessionData != null)
                    session.SessionData = request.SessionData;

                session.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var sessionDto = MapToChargingSessionDto(session);
                return ApiResponse<ChargingSessionDto>.Success(sessionDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating charging session {SessionId}", sessionId);
                return ApiResponse<ChargingSessionDto>.Failure("SESSION_UPDATE_ERROR", "Failed to update charging session");
            }
        }

        public async Task<ApiResponse<bool>> DeleteSessionAsync(string sessionId)
        {
            try
            {
                var session = await _context.ChargingSessions.FindAsync(sessionId);
                if (session == null)
                {
                    return ApiResponse<bool>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                _context.ChargingSessions.Remove(session);
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting charging session {SessionId}", sessionId);
                return ApiResponse<bool>.Failure("SESSION_DELETE_ERROR", "Failed to delete charging session");
            }
        }

        public async Task<ApiResponse<List<ActiveSessionDto>>> GetActiveSessionsAsync()
        {
            try
            {
                var activeSessions = await _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .Where(s => s.Status == "active" || s.Status == "starting")
                    .OrderByDescending(s => s.StartTime)
                    .ToListAsync();

                var activeSessionDtos = activeSessions.Select(session => new ActiveSessionDto
                {
                    Id = session.Id,
                    StationName = session.Station.Name,
                    ChargerName = $"Charger {session.ChargerId}",
                    UserName = session.User.Name,
                    StartTime = session.StartTime,
                    ElapsedTime = DateTime.UtcNow - session.StartTime,
                    EnergyConsumedSoFar = session.EnergyConsumed,
                    Status = session.Status,
                    BrandCode = session.BrandCode,
                    // These would come from real-time data in a production system
                    CurrentPower = null,
                    EstimatedTimeRemaining = null
                }).ToList();

                return ApiResponse<List<ActiveSessionDto>>.Success(activeSessionDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active sessions");
                return ApiResponse<List<ActiveSessionDto>>.Failure("ACTIVE_SESSIONS_ERROR", "Failed to retrieve active sessions");
            }
        }

        public async Task<ApiResponse<ChargingSessionStatsDto>> GetSessionStatsAsync(DateTime? from = null, DateTime? to = null)
        {
            try
            {
                var query = _context.ChargingSessions.AsQueryable();

                if (from.HasValue)
                    query = query.Where(s => s.StartTime >= from.Value);

                if (to.HasValue)
                    query = query.Where(s => s.StartTime <= to.Value);

                var sessions = await query.ToListAsync();

                var stats = new ChargingSessionStatsDto
                {
                    TotalSessions = sessions.Count,
                    ActiveSessions = sessions.Count(s => s.Status == "active" || s.Status == "starting"),
                    CompletedSessions = sessions.Count(s => s.Status == "completed"),
                    FailedSessions = sessions.Count(s => s.Status == "failed" || s.Status == "cancelled"),
                    TotalEnergyConsumed = sessions.Where(s => s.EnergyConsumed.HasValue).Sum(s => s.EnergyConsumed!.Value),
                    TotalRevenue = sessions.Where(s => s.TotalCost.HasValue).Sum(s => s.TotalCost!.Value),
                    AverageSessionDuration = sessions.Where(s => s.EndTime.HasValue).Any() 
                        ? (decimal)sessions.Where(s => s.EndTime.HasValue)
                            .Average(s => (s.EndTime!.Value - s.StartTime).TotalMinutes)
                        : 0,
                    AverageEnergyPerSession = sessions.Where(s => s.EnergyConsumed.HasValue).Any()
                        ? sessions.Where(s => s.EnergyConsumed.HasValue).Average(s => s.EnergyConsumed!.Value)
                        : 0,
                    SessionsByStatus = sessions.GroupBy(s => s.Status)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    SessionsByBrand = sessions.Where(s => !string.IsNullOrEmpty(s.BrandCode))
                        .GroupBy(s => s.BrandCode!)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    RevenueByBrand = sessions.Where(s => !string.IsNullOrEmpty(s.BrandCode) && s.TotalCost.HasValue)
                        .GroupBy(s => s.BrandCode!)
                        .ToDictionary(g => g.Key, g => g.Sum(s => s.TotalCost!.Value))
                };

                return ApiResponse<ChargingSessionStatsDto>.Success(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session statistics");
                return ApiResponse<ChargingSessionStatsDto>.Failure("SESSION_STATS_ERROR", "Failed to retrieve session statistics");
            }
        }

        public async Task<ApiResponse<List<SessionHistoryDto>>> GetSessionHistoryAsync(string? userId = null, int limit = 50)
        {
            try
            {
                var query = _context.ChargingSessions
                    .Include(s => s.Station)
                    .Include(s => s.User)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(userId))
                    query = query.Where(s => s.UserId == userId);

                var sessions = await query
                    .OrderByDescending(s => s.StartTime)
                    .Take(limit)
                    .ToListAsync();

                var historyDtos = sessions.Select(session => new SessionHistoryDto
                {
                    Id = session.Id,
                    StationName = session.Station.Name,
                    ChargerName = $"Charger {session.ChargerId}",
                    UserName = session.User.Name,
                    StartTime = session.StartTime,
                    EndTime = session.EndTime,
                    EnergyConsumed = session.EnergyConsumed,
                    TotalCost = session.TotalCost,
                    Status = session.Status,
                    BrandCode = session.BrandCode
                }).ToList();

                return ApiResponse<List<SessionHistoryDto>>.Success(historyDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session history");
                return ApiResponse<List<SessionHistoryDto>>.Failure("SESSION_HISTORY_ERROR", "Failed to retrieve session history");
            }
        }

        public async Task<ApiResponse<bool>> UpdateRealtimeDataAsync(SessionRealtimeUpdateRequest request)
        {
            try
            {
                var session = await _context.ChargingSessions.FindAsync(request.SessionId);
                if (session == null)
                {
                    return ApiResponse<bool>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                // In a production system, this would typically be stored in a separate real-time data store
                // For now, we'll store it in the session data
                var realtimeData = new Dictionary<string, object>();
                
                if (request.CurrentPower.HasValue)
                    realtimeData["currentPower"] = request.CurrentPower.Value;
                
                if (request.CurrentVoltage.HasValue)
                    realtimeData["currentVoltage"] = request.CurrentVoltage.Value;
                
                if (request.CurrentCurrent.HasValue)
                    realtimeData["currentCurrent"] = request.CurrentCurrent.Value;
                
                if (request.EnergyConsumedSoFar.HasValue)
                    realtimeData["energyConsumedSoFar"] = request.EnergyConsumedSoFar.Value;
                
                if (request.ElapsedTime.HasValue)
                    realtimeData["elapsedTime"] = request.ElapsedTime.Value.ToString();
                
                if (request.EstimatedTimeRemaining.HasValue)
                    realtimeData["estimatedTimeRemaining"] = request.EstimatedTimeRemaining.Value;
                
                if (!string.IsNullOrEmpty(request.Status))
                    realtimeData["status"] = request.Status;

                realtimeData["timestamp"] = request.Timestamp;

                // Update session data with real-time info
                session.SessionData ??= new Dictionary<string, object>();
                session.SessionData["realtimeData"] = realtimeData;
                
                // Update current energy consumed if provided
                if (request.EnergyConsumedSoFar.HasValue)
                    session.EnergyConsumed = request.EnergyConsumedSoFar.Value;

                session.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating real-time data for session {SessionId}", request.SessionId);
                return ApiResponse<bool>.Failure("REALTIME_UPDATE_ERROR", "Failed to update real-time data");
            }
        }

        public async Task<ApiResponse<ChargingSessionRealtimeDto>> GetRealtimeDataAsync(string sessionId)
        {
            try
            {
                var session = await _context.ChargingSessions.FindAsync(sessionId);
                if (session == null)
                {
                    return ApiResponse<ChargingSessionRealtimeDto>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                var realtimeDto = new ChargingSessionRealtimeDto();

                if (session.SessionData?.ContainsKey("realtimeData") == true)
                {
                    var realtimeData = session.SessionData["realtimeData"] as Dictionary<string, object>;
                    if (realtimeData != null)
                    {
                        if (realtimeData.TryGetValue("currentPower", out var power))
                            realtimeDto.CurrentPower = Convert.ToDecimal(power);
                        
                        if (realtimeData.TryGetValue("currentVoltage", out var voltage))
                            realtimeDto.CurrentVoltage = Convert.ToDecimal(voltage);
                        
                        if (realtimeData.TryGetValue("currentCurrent", out var current))
                            realtimeDto.CurrentCurrent = Convert.ToDecimal(current);
                        
                        if (realtimeData.TryGetValue("energyConsumedSoFar", out var energy))
                            realtimeDto.EnergyConsumedSoFar = Convert.ToDecimal(energy);
                        
                        if (realtimeData.TryGetValue("elapsedTime", out var elapsed))
                            TimeSpan.TryParse(elapsed.ToString(), out var elapsedTime);
                        
                        if (realtimeData.TryGetValue("estimatedTimeRemaining", out var remaining))
                            realtimeDto.EstimatedTimeRemaining = Convert.ToDecimal(remaining);
                        
                        if (realtimeData.TryGetValue("status", out var status))
                            realtimeDto.Status = status.ToString();
                        
                        if (realtimeData.TryGetValue("timestamp", out var timestamp))
                            realtimeDto.Timestamp = Convert.ToDateTime(timestamp);
                    }
                }

                return ApiResponse<ChargingSessionRealtimeDto>.Success(realtimeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting real-time data for session {SessionId}", sessionId);
                return ApiResponse<ChargingSessionRealtimeDto>.Failure("REALTIME_RETRIEVE_ERROR", "Failed to retrieve real-time data");
            }
        }

        public async Task<ApiResponse<bool>> EndSessionAsync(string sessionId, UpdateChargingSessionRequest request)
        {
            try
            {
                var session = await _context.ChargingSessions.FindAsync(sessionId);
                if (session == null)
                {
                    return ApiResponse<bool>.Failure("SESSION_NOT_FOUND", "Charging session not found");
                }

                if (session.Status == "completed" || session.Status == "failed" || session.Status == "cancelled")
                {
                    return ApiResponse<bool>.Failure("SESSION_ALREADY_ENDED", "Session has already ended");
                }

                session.EndTime = request.EndTime ?? DateTime.UtcNow;
                session.Status = request.Status ?? "completed";
                
                if (request.EnergyConsumed.HasValue)
                    session.EnergyConsumed = request.EnergyConsumed.Value;
                
                if (request.TotalCost.HasValue)
                    session.TotalCost = request.TotalCost.Value;
                
                if (!string.IsNullOrEmpty(request.FailureReason))
                    session.FailureReason = request.FailureReason;

                if (request.SessionData != null)
                    session.SessionData = request.SessionData;

                session.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ApiResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session {SessionId}", sessionId);
                return ApiResponse<bool>.Failure("SESSION_END_ERROR", "Failed to end session");
            }
        }

        private static ChargingSessionDto MapToChargingSessionDto(ChargingSession session)
        {
            return new ChargingSessionDto
            {
                Id = session.Id,
                StationId = session.StationId,
                StationName = session.Station.Name,
                ChargerId = session.ChargerId,
                ChargerName = $"Charger {session.ChargerId}",
                ConnectorType = session.ConnectorType,
                UserId = session.UserId,
                UserName = session.User.Name,
                UserEmail = session.User.Email,
                UserCardId = session.UserCardId,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                Duration = session.EndTime.HasValue ? session.EndTime.Value - session.StartTime : null,
                EnergyConsumed = session.EnergyConsumed,
                TotalCost = session.TotalCost,
                Status = session.Status,
                FailureReason = session.FailureReason,
                BrandCode = session.BrandCode,
                MaxChargingAmount = session.MaxChargingAmount,
                MaxChargingTime = session.MaxChargingTime,
                SessionData = session.SessionData,
                CreatedAt = session.CreatedAt,
                UpdatedAt = session.UpdatedAt
            };
        }
    }
}