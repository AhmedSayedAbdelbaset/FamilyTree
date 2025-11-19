using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Infrastructure;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) { _db = db; }

    [HttpGet("users")]
    public async Task<IActionResult> Users() => Ok(await _db.Users.Include(u => u.Role).ToListAsync());

    [HttpPost("users/{id}/block")]
    public async Task<IActionResult> Block(int id)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return NotFound();
        u.IsBlocked = true;
        await _db.SaveChangesAsync();
        return Ok();
    }
}
