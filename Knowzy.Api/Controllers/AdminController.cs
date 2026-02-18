using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Knowzy.Api.Data;
using Knowzy.Domain.DTOs;

namespace Knowzy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserInfo>>> GetUsers()
    {
        var users = await _db.Users
            .Include(u => u.Tenant)
            .Select(u => new UserInfo(
                u.Id,
                u.Email,
                "User", // Default role, Membership XipeLib adds role info
                u.TenantId,
                u.Tenant!.Name
            ))
            .ToListAsync();

        return Ok(users);
    }

    // XipeLib:AdminEndpoints
}
