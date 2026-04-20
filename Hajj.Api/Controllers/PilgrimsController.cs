using Hajj.Application.Common.Interfaces;
using Hajj.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hajj.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PilgrimsController : ControllerBase
{
    private readonly IPilgrimService _pilgrimService;

    public PilgrimsController(IPilgrimService pilgrimService)
    {
        _pilgrimService = pilgrimService;
    }

    [Authorize(Roles = "Pilgrim")]
    [HttpGet("me")]
    public async Task<ActionResult<Pilgrim>> GetMyProfile()
    {
        var pilgrimIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(pilgrimIdClaim)) return Unauthorized();

        var pilgrim = await _pilgrimService.GetPilgrimByIdAsync(Guid.Parse(pilgrimIdClaim));
        if (pilgrim == null) return NotFound();

        return Ok(pilgrim);
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pilgrim>>> GetPilgrims([FromQuery] int skip = 0, [FromQuery] int take = 20)
    {
        Guid? groupId = null;
        if (User.IsInRole("Supervisor"))
        {
            var groupIdClaim = User.FindFirst("groupId")?.Value;
            if (Guid.TryParse(groupIdClaim, out var parsedGroupId))
            {
                groupId = parsedGroupId;
            }
        }

        var pilgrims = await _pilgrimService.GetAllPilgrimsAsync(groupId, skip, take);
        return Ok(pilgrims);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pilgrim>> GetPilgrim(Guid id)
    {
        var pilgrim = await _pilgrimService.GetPilgrimByIdAsync(id);
        if (pilgrim == null) return NotFound();

        // Security Check: Supervisor can only see their own group's pilgrims
        if (User.IsInRole("Supervisor"))
        {
            var groupIdClaim = User.FindFirst("groupId")?.Value;
            if (pilgrim.GroupId.ToString() != groupIdClaim)
            {
                return Forbid();
            }
        }

        return Ok(pilgrim);
    }

    [HttpPost]
    public async Task<ActionResult<Pilgrim>> CreatePilgrim([FromBody] Pilgrim pilgrim)
    {
        // Security: Force Supervisor's GroupId
        if (User.IsInRole("Supervisor"))
        {
            var groupIdClaim = User.FindFirst("groupId")?.Value;
            if (Guid.TryParse(groupIdClaim, out var parsedGroupId))
            {
                pilgrim.GroupId = parsedGroupId;
            }
        }

        var created = await _pilgrimService.CreatePilgrimAsync(pilgrim);
        return CreatedAtAction(nameof(GetPilgrim), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePilgrim(Guid id, [FromBody] Pilgrim pilgrim)
    {
        if (id != pilgrim.Id) return BadRequest();
        
        var existing = await _pilgrimService.GetPilgrimByIdAsync(id);
        if (existing == null) return NotFound();

        // Security: Supervisor can only update their own group's pilgrims
        if (User.IsInRole("Supervisor"))
        {
            var groupIdClaim = User.FindFirst("groupId")?.Value;
            if (existing.GroupId.ToString() != groupIdClaim)
            {
                return Forbid();
            }
            // Ensure they don't change the GroupId
            pilgrim.GroupId = existing.GroupId;
        }
        
        var success = await _pilgrimService.UpdatePilgrimAsync(pilgrim);
        if (!success) return NotFound();
        
        return NoContent();
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePilgrim(Guid id)
    {
        var existing = await _pilgrimService.GetPilgrimByIdAsync(id);
        if (existing == null) return NotFound();

        // Security: Supervisor can only delete their own group's pilgrims
        if (User.IsInRole("Supervisor"))
        {
            var groupIdClaim = User.FindFirst("groupId")?.Value;
            if (existing.GroupId.ToString() != groupIdClaim)
            {
                return Forbid();
            }
        }

        var success = await _pilgrimService.DeletePilgrimAsync(id);
        if (!success) return NotFound();
        
        return NoContent();
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpPost("{id}/generate-qr")]
    public async Task<ActionResult<string>> GenerateQr(Guid id)
    {
        try
        {
            var token = await _pilgrimService.GenerateNewQrTokenAsync(id);
            return Ok(new { qrToken = token });
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
