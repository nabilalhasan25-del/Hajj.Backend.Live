using Hajj.Infrastructure.Persistence;
using Hajj.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hajj.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Only Super Admins can manage groups
public class GroupsController : ControllerBase
{
    private readonly HajjDbContext _context;

    public GroupsController(HajjDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Group>>> GetGroups()
    {
        return await _context.Groups
            .Include(g => g.Pilgrims)
            .OrderBy(g => g.Name)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Group>> GetGroup(Guid id)
    {
        var group = await _context.Groups
            .Include(g => g.Pilgrims)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null) return NotFound();
        return group;
    }

    [HttpPost]
    public async Task<ActionResult<Group>> CreateGroup(Group group)
    {
        try
        {
            if (string.IsNullOrEmpty(group.Name))
                return BadRequest(new { message = "اسم المجموعة مطلوب" });

            // Check if name already exists
            var exists = await _context.Groups.AnyAsync(g => g.Name == group.Name);
            if (exists)
                return BadRequest(new { message = "يوجد مجموعة بنفس هذا الاسم بالفعل" });

            if (group.Id == Guid.Empty) group.Id = Guid.NewGuid();
            
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGroup), new { id = group.Id }, group);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "حدث خطأ أثناء حفظ المجموعة: " + ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGroup(Guid id, Group group)
    {
        if (id != group.Id) return BadRequest();

        _context.Entry(group).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Groups.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroup(Guid id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null) return NotFound();

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
