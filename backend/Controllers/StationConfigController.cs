using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.DTOs;
using AdminPanel.Services;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/admin/v1/stations/{stationId}/config")]
[Authorize]
public class StationConfigController : ControllerBase
{
    private readonly IStationConfigService _configService;
    private readonly ILogger<StationConfigController> _logger;

    public StationConfigController(IStationConfigService configService, ILogger<StationConfigController> logger)
    {
        _configService = configService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<StationConfiguration>>> GetStationConfiguration(string stationId)
    {
        try
        {
            var config = await _configService.GetStationConfigurationAsync(stationId);
            return Ok(ApiResponse<StationConfiguration>.Success(config));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationConfiguration>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting configuration for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<StationConfiguration>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving station configuration"));
        }
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<StationConfiguration>>> UpdateStationConfiguration(
        string stationId, 
        [FromBody] StationConfigurationUpdateRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StationConfiguration>.Failure(
                    "INVALID_INPUT", 
                    "Invalid configuration data",
                    ModelState));
            }

            var config = await _configService.UpdateStationConfigurationAsync(stationId, request);
            
            // Validate the updated configuration
            var isValid = await _configService.ValidateConfigurationAsync(config);
            if (!isValid)
            {
                return BadRequest(ApiResponse<StationConfiguration>.Failure(
                    "INVALID_CONFIGURATION", 
                    "Configuration validation failed"));
            }

            return Ok(ApiResponse<StationConfiguration>.Success(config));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationConfiguration>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating configuration for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<StationConfiguration>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while updating station configuration"));
        }
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ApiResponse<bool>>> ValidateConfiguration(
        string stationId, 
        [FromBody] StationConfiguration config)
    {
        try
        {
            var isValid = await _configService.ValidateConfigurationAsync(config);
            return Ok(ApiResponse<bool>.Success(isValid));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating configuration for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<bool>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while validating configuration"));
        }
    }

    [HttpPost("templates/{templateId}/apply")]
    public async Task<ActionResult<ApiResponse<StationConfiguration>>> ApplyConfigurationTemplate(
        string stationId, 
        string templateId)
    {
        try
        {
            var config = await _configService.ApplyConfigurationTemplateAsync(stationId, templateId);
            return Ok(ApiResponse<StationConfiguration>.Success(config));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationConfiguration>.Failure(
                "STATION_OR_TEMPLATE_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying template {TemplateId} to station {StationId}", templateId, stationId);
            return StatusCode(500, ApiResponse<StationConfiguration>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while applying configuration template"));
        }
    }

    [HttpPost("backup")]
    public async Task<ActionResult<ApiResponse<ConfigurationBackup>>> CreateConfigurationBackup(
        string stationId,
        [FromBody] CreateBackupRequest? request = null)
    {
        try
        {
            var backup = await _configService.CreateConfigurationBackupAsync(stationId);
            
            if (request != null)
            {
                if (!string.IsNullOrEmpty(request.BackupName))
                    backup.BackupName = request.BackupName;
                
                if (!string.IsNullOrEmpty(request.Notes))
                    backup.Notes = request.Notes;
            }

            return Ok(ApiResponse<ConfigurationBackup>.Success(backup));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<ConfigurationBackup>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating backup for station {StationId}", stationId);
            return StatusCode(500, ApiResponse<ConfigurationBackup>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while creating configuration backup"));
        }
    }

    [HttpPost("backup/{backupId}/restore")]
    public async Task<ActionResult<ApiResponse<StationConfiguration>>> RestoreConfigurationFromBackup(
        string stationId, 
        string backupId)
    {
        try
        {
            var config = await _configService.RestoreConfigurationFromBackupAsync(stationId, backupId);
            return Ok(ApiResponse<StationConfiguration>.Success(config));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StationConfiguration>.Failure(
                "STATION_OR_BACKUP_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring backup {BackupId} for station {StationId}", backupId, stationId);
            return StatusCode(500, ApiResponse<StationConfiguration>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while restoring configuration from backup"));
        }
    }
}

[ApiController]
[Route("api/admin/v1/config")]
[Authorize]
public class GlobalConfigController : ControllerBase
{
    private readonly IStationConfigService _configService;
    private readonly ILogger<GlobalConfigController> _logger;

    public GlobalConfigController(IStationConfigService configService, ILogger<GlobalConfigController> logger)
    {
        _configService = configService;
        _logger = logger;
    }

    [HttpGet("templates")]
    public async Task<ActionResult<ApiResponse<List<ConfigurationTemplate>>>> GetConfigurationTemplates()
    {
        try
        {
            var templates = await _configService.GetConfigurationTemplatesAsync();
            return Ok(ApiResponse<List<ConfigurationTemplate>>.Success(templates));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting configuration templates");
            return StatusCode(500, ApiResponse<List<ConfigurationTemplate>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while retrieving configuration templates"));
        }
    }

    [HttpPost("bulk-update")]
    public async Task<ActionResult<ApiResponse<List<StationConfiguration>>>> BulkUpdateConfiguration(
        [FromBody] BulkConfigUpdateRequest request)
    {
        try
        {
            if (!ModelState.IsValid || request.StationIds == null || !request.StationIds.Any())
            {
                return BadRequest(ApiResponse<List<StationConfiguration>>.Failure(
                    "INVALID_INPUT", 
                    "Station IDs are required for bulk update"));
            }

            var configurations = await _configService.BulkUpdateConfigurationAsync(request.StationIds, request.Configuration);
            return Ok(ApiResponse<List<StationConfiguration>>.Success(configurations));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing bulk configuration update");
            return StatusCode(500, ApiResponse<List<StationConfiguration>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while performing bulk configuration update"));
        }
    }

    [HttpPost("compare")]
    public async Task<ActionResult<ApiResponse<List<ConfigurationDiff>>>> CompareConfigurations(
        [FromBody] ConfigurationComparisonRequest request)
    {
        try
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(request.StationId1) || string.IsNullOrEmpty(request.StationId2))
            {
                return BadRequest(ApiResponse<List<ConfigurationDiff>>.Failure(
                    "INVALID_INPUT", 
                    "Two station IDs are required for comparison"));
            }

            var diffs = await _configService.CompareConfigurationsAsync(request.StationId1, request.StationId2);
            return Ok(ApiResponse<List<ConfigurationDiff>>.Success(diffs));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<List<ConfigurationDiff>>.Failure(
                "STATION_NOT_FOUND", 
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error comparing configurations between stations {Station1} and {Station2}", 
                request.StationId1, request.StationId2);
            return StatusCode(500, ApiResponse<List<ConfigurationDiff>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while comparing configurations"));
        }
    }
}

public class CreateBackupRequest
{
    public string BackupName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class BulkConfigUpdateRequest
{
    public List<string> StationIds { get; set; } = new();
    public StationConfigurationUpdateRequest Configuration { get; set; } = new();
}

public class ConfigurationComparisonRequest
{
    public string StationId1 { get; set; } = string.Empty;
    public string StationId2 { get; set; } = string.Empty;
}