using Microsoft.AspNetCore.Mvc;
using Services;
using Microsoft.AspNetCore.Authorization;

namespace Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supervisor,Admin")]
public class SupervisorController : ControllerBase
{
    private readonly IFamilyService _family;
    public SupervisorController(IFamilyService family) { _family = family; }

    [HttpGet("requests/pending")]
    public async Task<IActionResult> Pending() => Ok(await _family.GetPendingRequestsAsync());

    [HttpPost("request/{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        await _family.ApproveRequestAsync(id, userId);
        return Ok();
    }
}
