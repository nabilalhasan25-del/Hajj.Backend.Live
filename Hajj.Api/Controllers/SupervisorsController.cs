using Hajj.Infrastructure.Persistence;
using Hajj.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hajj.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Only Super Admins can manage supervisors
public class SupervisorsController : ControllerBase
{
    private readonly HajjDbContext _context;

    public SupervisorsController(HajjDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Supervisor>>> GetSupervisors()
    {
        return await _context.Supervisors
            .OrderBy(s => s.FullName)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Supervisor>> GetSupervisor(Guid id)
    {
        var supervisor = await _context.Supervisors
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supervisor == null) return NotFound();
        return supervisor;
    }

    [HttpPost]
    public async Task<ActionResult<Supervisor>> CreateSupervisor(Supervisor supervisor)
    {
        try
        {
            // Validate mapping
            if (string.IsNullOrEmpty(supervisor.Email))
                return BadRequest(new { message = "البريد الإلكتروني مطلوب" });

            if (supervisor.GroupId == Guid.Empty)
                return BadRequest(new { message = "يجب تحديد مجموعة للمشرف" });

            // Check if email already exists as a supervisor
            var exists = await _context.Supervisors.AnyAsync(s => s.Email == supervisor.Email);
            if (exists)
                return BadRequest(new { message = "هذا البريد الإلكتروني مسجل لمشرف آخر بالفعل" });

            if (supervisor.Id == Guid.Empty) supervisor.Id = Guid.NewGuid();
            supervisor.CreatedAt = DateTime.UtcNow;

            _context.Supervisors.Add(supervisor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupervisor), new { id = supervisor.Id }, supervisor);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "حدث خطأ أثناء حفظ المشرف: " + ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSupervisor(Guid id, Supervisor supervisor)
    {
        if (id != supervisor.Id) return BadRequest();

        _context.Entry(supervisor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Supervisors.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSupervisor(Guid id)
    {
        var supervisor = await _context.Supervisors.FindAsync(id);
        if (supervisor == null) return NotFound();

        _context.Supervisors.Remove(supervisor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
