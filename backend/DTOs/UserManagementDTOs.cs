using System.ComponentModel.DataAnnotations;

namespace AdminPanel.DTOs;

public class CreateUserRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "editor";

    public List<string> BrandAccess { get; set; } = new();

    public Dictionary<string, List<string>> Permissions { get; set; } = new();

    [MaxLength(20)]
    public string Status { get; set; } = "active";
}

public class UpdateUserRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "editor";

    public List<string> BrandAccess { get; set; } = new();

    public Dictionary<string, List<string>> Permissions { get; set; } = new();

    [MaxLength(20)]
    public string Status { get; set; } = "active";
}

public class UserSearchRequest
{
    public int Page { get; set; } = 1;
    public int PerPage { get; set; } = 20;
    public string? Search { get; set; }
    public string? Role { get; set; }
    public string? Status { get; set; }
    public string? BrandFilter { get; set; }
    public string SortBy { get; set; } = "name";
    public string SortOrder { get; set; } = "asc";
}

public class SetUserPasswordRequest
{
    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}

public class UserListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<string> BrandAccess { get; set; } = new();
    public DateTime? LastLogin { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UserStatsDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }
    public Dictionary<string, int> UsersByRole { get; set; } = new();
    public Dictionary<string, int> UsersByBrand { get; set; } = new();
    public int UsersLoggedInLast7Days { get; set; }
    public int UsersLoggedInLast30Days { get; set; }
}