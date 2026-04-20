using System.Security.Claims;
using Hajj.Application.Common.Interfaces;
using Hajj.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hajj.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires login (either Admin or Pilgrim)
public class TrackingController : ControllerBase
{
    private readonly ITrackingService _trackingService;

    public TrackingController(ITrackingService trackingService)
    {
        _trackingService = trackingService;
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncLocation([FromBody] TrackingLog log)
    {
        // For pilgrims, we ensure they are logging their OWN location
        if (User.IsInRole("Pilgrim"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null && Guid.Parse(userId) != log.PilgrimId)
            {
                return Forbid();
            }
        }

        var success = await _trackingService.LogLocationAsync(log);
        if (!success) return BadRequest(new { message = "فشل تحديث الموقع" });

        return Ok(new { message = "تم التحديث بنجاح" });
    }

    [HttpGet("history/{pilgrimId}")]
    [Authorize(Roles = "Admin")] // Only admins can see history
    public async Task<ActionResult<IEnumerable<TrackingLog>>> GetHistory(Guid pilgrimId, [FromQuery] DateTime? from)
    {
        var history = await _trackingService.GetPilgrimHistoryAsync(pilgrimId, from);
        return Ok(history);
    }

    [HttpGet("latest/{pilgrimId}")]
    public async Task<ActionResult<TrackingLog>> GetLatest(Guid pilgrimId)
    {
        var latest = await _trackingService.GetLatestLocationAsync(pilgrimId);
        if (latest == null) return NotFound();
        return Ok(latest);
    }
}
