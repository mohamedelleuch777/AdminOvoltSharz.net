using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminPanel.Services;
using AdminPanel.DTOs;

namespace AdminPanel.Controllers
{
    [ApiController]
    [Route("api/admin/v1/charging-sessions")]
    [Authorize]
    public class ChargingSessionsController : ControllerBase
    {
        private readonly IChargingSessionService _chargingSessionService;
        private readonly ILogger<ChargingSessionsController> _logger;

        public ChargingSessionsController(
            IChargingSessionService chargingSessionService,
            ILogger<ChargingSessionsController> logger)
        {
            _chargingSessionService = chargingSessionService;
            _logger = logger;
        }

        /// <summary>
        /// Get all charging sessions with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResult<ChargingSessionDto>>>> GetSessions(
            [FromQuery] ChargingSessionSearchRequest request)
        {
            var result = await _chargingSessionService.GetSessionsAsync(request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get charging session by ID
        /// </summary>
        [HttpGet("{sessionId}")]
        public async Task<ActionResult<ApiResponse<ChargingSessionDto>>> GetSessionById(string sessionId)
        {
            var result = await _chargingSessionService.GetSessionByIdAsync(sessionId);
            return result.Ok ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Create a new charging session
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ChargingSessionDto>>> CreateSession(
            [FromBody] CreateChargingSessionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _chargingSessionService.CreateSessionAsync(request);
            
            if (result.Ok)
                return CreatedAtAction(nameof(GetSessionById), new { sessionId = result.Data!.Id }, result);
            
            return BadRequest(result);
        }

        /// <summary>
        /// Update an existing charging session
        /// </summary>
        [HttpPut("{sessionId}")]
        public async Task<ActionResult<ApiResponse<ChargingSessionDto>>> UpdateSession(
            string sessionId,
            [FromBody] UpdateChargingSessionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _chargingSessionService.UpdateSessionAsync(sessionId, request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Delete a charging session
        /// </summary>
        [HttpDelete("{sessionId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteSession(string sessionId)
        {
            var result = await _chargingSessionService.DeleteSessionAsync(sessionId);
            return result.Ok ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Get all active charging sessions
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<List<ActiveSessionDto>>>> GetActiveSessions()
        {
            var result = await _chargingSessionService.GetActiveSessionsAsync();
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get charging session statistics
        /// </summary>
        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponse<ChargingSessionStatsDto>>> GetSessionStats(
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null)
        {
            var result = await _chargingSessionService.GetSessionStatsAsync(from, to);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get session history
        /// </summary>
        [HttpGet("history")]
        public async Task<ActionResult<ApiResponse<List<SessionHistoryDto>>>> GetSessionHistory(
            [FromQuery] string? userId = null,
            [FromQuery] int limit = 50)
        {
            var result = await _chargingSessionService.GetSessionHistoryAsync(userId, limit);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Update real-time data for a charging session
        /// </summary>
        [HttpPost("{sessionId}/realtime")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateRealtimeData(
            string sessionId,
            [FromBody] SessionRealtimeUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Ensure the session ID matches
            request.SessionId = sessionId;

            var result = await _chargingSessionService.UpdateRealtimeDataAsync(request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get real-time data for a charging session
        /// </summary>
        [HttpGet("{sessionId}/realtime")]
        public async Task<ActionResult<ApiResponse<ChargingSessionRealtimeDto>>> GetRealtimeData(string sessionId)
        {
            var result = await _chargingSessionService.GetRealtimeDataAsync(sessionId);
            return result.Ok ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// End a charging session
        /// </summary>
        [HttpPost("{sessionId}/end")]
        public async Task<ActionResult<ApiResponse<bool>>> EndSession(
            string sessionId,
            [FromBody] UpdateChargingSessionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _chargingSessionService.EndSessionAsync(sessionId, request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get sessions by station ID
        /// </summary>
        [HttpGet("by-station/{stationId}")]
        public async Task<ActionResult<ApiResponse<PaginatedResult<ChargingSessionDto>>>> GetSessionsByStation(
            string stationId,
            [FromQuery] int page = 1,
            [FromQuery] int perPage = 20,
            [FromQuery] string? status = null)
        {
            var request = new ChargingSessionSearchRequest
            {
                StationId = stationId,
                Page = page,
                PerPage = perPage,
                Status = status,
                SortBy = "startTime",
                SortOrder = "desc"
            };

            var result = await _chargingSessionService.GetSessionsAsync(request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get sessions by user ID
        /// </summary>
        [HttpGet("by-user/{userId}")]
        public async Task<ActionResult<ApiResponse<PaginatedResult<ChargingSessionDto>>>> GetSessionsByUser(
            string userId,
            [FromQuery] int page = 1,
            [FromQuery] int perPage = 20,
            [FromQuery] string? status = null)
        {
            var request = new ChargingSessionSearchRequest
            {
                UserId = userId,
                Page = page,
                PerPage = perPage,
                Status = status,
                SortBy = "startTime",
                SortOrder = "desc"
            };

            var result = await _chargingSessionService.GetSessionsAsync(request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get today's sessions
        /// </summary>
        [HttpGet("today")]
        public async Task<ActionResult<ApiResponse<PaginatedResult<ChargingSessionDto>>>> GetTodaysSessions(
            [FromQuery] int page = 1,
            [FromQuery] int perPage = 20)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var request = new ChargingSessionSearchRequest
            {
                Page = page,
                PerPage = perPage,
                StartDateFrom = today,
                StartDateTo = tomorrow,
                SortBy = "startTime",
                SortOrder = "desc"
            };

            var result = await _chargingSessionService.GetSessionsAsync(request);
            return result.Ok ? Ok(result) : BadRequest(result);
        }
    }
}