using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.DTOs;
using AdminPanel.Models;

namespace AdminPanel.Services;

public class UserManagementService : IUserManagementService
{
    private readonly AdminPanelDbContext _context;
    private readonly IAuthService _authService;
    private readonly ILogger<UserManagementService> _logger;

    public UserManagementService(
        AdminPanelDbContext context, 
        IAuthService authService, 
        ILogger<UserManagementService> logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

    public async Task<(List<UserListItemDto> Users, int TotalCount)> GetUsersAsync(UserSearchRequest request)
    {
        try
        {
            var query = _context.Users.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(u => u.Name.Contains(request.Search) || 
                                        u.Email.Contains(request.Search));
            }

            // Apply role filter
            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                query = query.Where(u => u.Role == request.Role);
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(u => u.Status == request.Status);
            }

            // Apply brand filter
            if (!string.IsNullOrWhiteSpace(request.BrandFilter))
            {
                query = query.Where(u => u.BrandAccess.Contains(request.BrandFilter));
            }

            // Apply sorting
            query = request.SortBy.ToLower() switch
            {
                "name" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.Name) 
                    : query.OrderBy(u => u.Name),
                "email" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.Email) 
                    : query.OrderBy(u => u.Email),
                "role" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.Role) 
                    : query.OrderBy(u => u.Role),
                "status" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.Status) 
                    : query.OrderBy(u => u.Status),
                "createdat" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.CreatedAt) 
                    : query.OrderBy(u => u.CreatedAt),
                "lastlogin" => request.SortOrder.ToLower() == "desc" 
                    ? query.OrderByDescending(u => u.LastLogin) 
                    : query.OrderBy(u => u.LastLogin),
                _ => query.OrderBy(u => u.Name)
            };

            var totalCount = await query.CountAsync();

            var users = await query
                .Skip((request.Page - 1) * request.PerPage)
                .Take(request.PerPage)
                .Select(u => new UserListItemDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role,
                    BrandAccess = u.BrandAccess,
                    LastLogin = u.LastLogin,
                    Status = u.Status,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync();

            return (users, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return (new List<UserListItemDto>(), 0);
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                BrandAccess = user.BrandAccess,
                Permissions = user.Permissions,
                LastLogin = user.LastLogin,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return null;
        }
    }

    public async Task<UserDto?> CreateUserAsync(CreateUserRequest request)
    {
        try
        {
            // Check if user with email already exists
            var existingUser = await _authService.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return null; // User already exists
            }

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Name = request.Name,
                Email = request.Email,
                PasswordHash = await _authService.HashPasswordAsync(request.Password),
                Role = request.Role,
                BrandAccess = request.BrandAccess,
                Permissions = request.Permissions,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                BrandAccess = user.BrandAccess,
                Permissions = user.Permissions,
                LastLogin = user.LastLogin,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return null;
        }
    }

    public async Task<UserDto?> UpdateUserAsync(string id, UpdateUserRequest request)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            // Check if email is already taken by another user
            if (user.Email != request.Email)
            {
                var existingUser = await _authService.GetUserByEmailAsync(request.Email);
                if (existingUser != null && existingUser.Id != id)
                {
                    return null; // Email already taken
                }
            }

            user.Name = request.Name;
            user.Email = request.Email;
            user.Role = request.Role;
            user.BrandAccess = request.BrandAccess;
            user.Permissions = request.Permissions;
            user.Status = request.Status;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                BrandAccess = user.BrandAccess,
                Permissions = user.Permissions,
                LastLogin = user.LastLogin,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return null;
        }
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return false;
        }
    }

    public async Task<bool> SetUserPasswordAsync(string id, SetUserPasswordRequest request)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.PasswordHash = await _authService.HashPasswordAsync(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting password for user {UserId}", id);
            return false;
        }
    }

    public async Task<UserStatsDto> GetUserStatsAsync()
    {
        try
        {
            var totalUsers = await _context.Users.CountAsync();
            var activeUsers = await _context.Users.CountAsync(u => u.Status == "active");
            var inactiveUsers = await _context.Users.CountAsync(u => u.Status == "inactive");

            var usersByRole = await _context.Users
                .GroupBy(u => u.Role)
                .Select(g => new { Role = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Role, x => x.Count);

            var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

            var recentLogins7Days = await _context.Users
                .CountAsync(u => u.LastLogin >= sevenDaysAgo);

            var recentLogins30Days = await _context.Users
                .CountAsync(u => u.LastLogin >= thirtyDaysAgo);

            return new UserStatsDto
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,
                UsersByRole = usersByRole,
                UsersLoggedInLast7Days = recentLogins7Days,
                UsersLoggedInLast30Days = recentLogins30Days
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user stats");
            return new UserStatsDto();
        }
    }

    public async Task<bool> DeactivateUserAsync(string id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.Status = "inactive";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user {UserId}", id);
            return false;
        }
    }

    public async Task<bool> ActivateUserAsync(string id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.Status = "active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user {UserId}", id);
            return false;
        }
    }

    public async Task<List<string>> GetAvailableRolesAsync()
    {
        return await Task.FromResult(new List<string> 
        { 
            "admin", 
            "manager", 
            "editor", 
            "viewer" 
        });
    }

    public async Task<List<string>> GetAvailableBrandsAsync()
    {
        // In a real implementation, this might come from a brands table
        // For now, return some common brand names
        return await Task.FromResult(new List<string> 
        { 
            "Tesla", 
            "ChargePoint", 
            "EVgo", 
            "Electrify America", 
            "Blink" 
        });
    }
}