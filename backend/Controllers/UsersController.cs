using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.DTOs;
using AdminPanel.Services;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/admin/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserManagementService userManagementService, ILogger<UsersController> logger)
    {
        _userManagementService = userManagementService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserListItemDto>>>> GetUsers([FromQuery] UserSearchRequest request)
    {
        try
        {
            var (users, totalCount) = await _userManagementService.GetUsersAsync(request);

            var meta = new PaginationMeta
            {
                Page = request.Page,
                PerPage = request.PerPage,
                Total = totalCount
            };

            return Ok(ApiResponse<List<UserListItemDto>>.Success(users, meta));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return StatusCode(500, ApiResponse<List<UserListItemDto>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while getting users"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<UserDto>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponse<UserDto>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found"));
            }

            return Ok(ApiResponse<UserDto>.Success(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return StatusCode(500, ApiResponse<UserDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while getting user"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<UserDto>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            var user = await _userManagementService.CreateUserAsync(request);
            if (user == null)
            {
                return BadRequest(ApiResponse<UserDto>.Failure(
                    "USER_EXISTS", 
                    "User with this email already exists"));
            }

            return CreatedAtAction(
                nameof(GetUser), 
                new { id = user.Id }, 
                ApiResponse<UserDto>.Success(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, ApiResponse<UserDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while creating user"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(string id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<UserDto>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<UserDto>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            var user = await _userManagementService.UpdateUserAsync(id, request);
            if (user == null)
            {
                return NotFound(ApiResponse<UserDto>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found or email already taken"));
            }

            return Ok(ApiResponse<UserDto>.Success(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(500, ApiResponse<UserDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while updating user"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            var success = await _userManagementService.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "User deleted successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while deleting user"));
        }
    }

    [HttpPost("{id}/password")]
    public async Task<ActionResult<ApiResponse<object>>> SetUserPassword(string id, [FromBody] SetUserPasswordRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "Invalid input data",
                    ModelState));
            }

            var success = await _userManagementService.SetUserPasswordAsync(id, request);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "Password updated successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting password for user {UserId}", id);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while setting password"));
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult<ApiResponse<object>>> ActivateUser(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            var success = await _userManagementService.ActivateUserAsync(id);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "User activated successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user {UserId}", id);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while activating user"));
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult<ApiResponse<object>>> DeactivateUser(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(ApiResponse<object>.Failure(
                    "INVALID_INPUT", 
                    "User ID is required"));
            }

            var success = await _userManagementService.DeactivateUserAsync(id);
            if (!success)
            {
                return NotFound(ApiResponse<object>.Failure(
                    "USER_NOT_FOUND", 
                    "User not found"));
            }

            return Ok(ApiResponse<object>.Success(new { message = "User deactivated successfully" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user {UserId}", id);
            return StatusCode(500, ApiResponse<object>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while deactivating user"));
        }
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<UserStatsDto>>> GetUserStats()
    {
        try
        {
            var stats = await _userManagementService.GetUserStatsAsync();
            return Ok(ApiResponse<UserStatsDto>.Success(stats));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user stats");
            return StatusCode(500, ApiResponse<UserStatsDto>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while getting user stats"));
        }
    }

    [HttpGet("roles")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetAvailableRoles()
    {
        try
        {
            var roles = await _userManagementService.GetAvailableRolesAsync();
            return Ok(ApiResponse<List<string>>.Success(roles));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available roles");
            return StatusCode(500, ApiResponse<List<string>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while getting available roles"));
        }
    }

    [HttpGet("brands")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetAvailableBrands()
    {
        try
        {
            var brands = await _userManagementService.GetAvailableBrandsAsync();
            return Ok(ApiResponse<List<string>>.Success(brands));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available brands");
            return StatusCode(500, ApiResponse<List<string>>.Failure(
                "INTERNAL_ERROR", 
                "An error occurred while getting available brands"));
        }
    }
}