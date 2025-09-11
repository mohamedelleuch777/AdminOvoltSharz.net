using AdminPanel.DTOs;
using AdminPanel.Models;

namespace AdminPanel.Services;

public interface IUserManagementService
{
    Task<(List<UserListItemDto> Users, int TotalCount)> GetUsersAsync(UserSearchRequest request);
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<UserDto?> CreateUserAsync(CreateUserRequest request);
    Task<UserDto?> UpdateUserAsync(string id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> SetUserPasswordAsync(string id, SetUserPasswordRequest request);
    Task<UserStatsDto> GetUserStatsAsync();
    Task<bool> DeactivateUserAsync(string id);
    Task<bool> ActivateUserAsync(string id);
    Task<List<string>> GetAvailableRolesAsync();
    Task<List<string>> GetAvailableBrandsAsync();
}