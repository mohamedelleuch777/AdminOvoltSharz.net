using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.DTOs;

namespace AdminPanel.Controllers;

[Authorize]
[ApiController]
[Route("api/admin/v1/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AdminPanelDbContext _context;

    public DashboardController(AdminPanelDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<object>>> GetStats()
    {
        try
        {
            var stats = new
            {
                totalForms = await _context.FormSubmissions.CountAsync(),
                totalProducts = await _context.Products.CountAsync(),
                totalStations = await _context.Stations.CountAsync(),
                totalUsers = await _context.Users.CountAsync()
            };

            return Ok(ApiResponse<object>.Success(stats));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Failure("INTERNAL_ERROR", $"An error occurred: {ex.Message}"));
        }
    }

    [HttpGet("recent-forms")]
    public async Task<ActionResult<ApiResponse<object>>> GetRecentForms()
    {
        try
        {
            var recentForms = await _context.FormSubmissions
                .OrderByDescending(f => f.CreatedAt)
                .Take(10)
                .Select(f => new
                {
                    f.Id,
                    f.Type,
                    f.Status,
                    f.Brand,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.Success(recentForms));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Failure("INTERNAL_ERROR", $"An error occurred: {ex.Message}"));
        }
    }

    [HttpGet("recent-products")]
    public async Task<ActionResult<ApiResponse<object>>> GetRecentProducts()
    {
        try
        {
            var recentProducts = await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Brand,
                    p.Status,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.Success(recentProducts));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<object>.Failure("INTERNAL_ERROR", $"An error occurred: {ex.Message}"));
        }
    }
}