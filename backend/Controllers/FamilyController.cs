using Microsoft.AspNetCore.Mvc;
using Services;
using Models;
using Microsoft.AspNetCore.Authorization;

namespace Controllers;
[ApiController]
[Route("api/[controller]")]
public class FamilyController : ControllerBase
{
    private readonly IFamilyService _family;
    public FamilyController(IFamilyService family) { _family = family; }

    [HttpGet("{treeId}")]
    [Authorize]
    public async Task<IActionResult> GetTree(int treeId)
    {
        var tree = await _family.GetTreeAsync(treeId);
        if (tree == null) return NotFound();
        return Ok(tree);
    }

    [HttpPost("{treeId}/member")]
    [Authorize(Roles = "Supervisor,Admin")]
    public async Task<IActionResult> AddMember(int treeId, [FromBody] FamilyMember member)
    {
        var added = await _family.AddMemberAsync(treeId, member);
        return Ok(added);
    }

    [HttpDelete("member/{memberId}")]
    [Authorize(Roles = "Supervisor,Admin")]
    public async Task<IActionResult> DeleteMember(int memberId)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        await _family.DeleteMemberAsync(memberId, userId);
        return NoContent();
    }

    [HttpPost("member/{memberId}/request")]
    [Authorize]
    public async Task<IActionResult> CreateRequest(int memberId, [FromBody] UpdateRequest req)
    {
        req.FamilyMemberId = memberId;
        var res = await _family.CreateUpdateRequestAsync(req);
        return Ok(res);
    }
}
