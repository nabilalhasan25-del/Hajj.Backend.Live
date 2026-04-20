using Hajj.Application.Common.Interfaces;
using Hajj.Domain.Entities;
using Hajj.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hajj.Infrastructure.Services;

public class PilgrimService : IPilgrimService
{
    private readonly HajjDbContext _context;

    public PilgrimService(HajjDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pilgrim>> GetAllPilgrimsAsync(Guid? groupId = null, int skip = 0, int take = 20)
    {
        var query = _context.Pilgrims.AsQueryable();
        
        if (groupId.HasValue)
        {
            query = query.Where(p => p.GroupId == groupId.Value);
        }
            
        return await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Pilgrim?> GetPilgrimByIdAsync(Guid id)
    {
        return await _context.Pilgrims
            .Include(p => p.TrackingLogs)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task UpdatePilgrimLocationAsync(Guid id, double lat, double lng, int battery)
    {
        var pilgrim = await _context.Pilgrims.FindAsync(id);
        if (pilgrim != null)
        {
            pilgrim.Latitude = lat;
            pilgrim.Longitude = lng;
            pilgrim.BatteryLevel = battery;
            pilgrim.UpdatedAt = DateTime.UtcNow;

            // Optional: Create a log entry for history
            _context.TrackingLogs.Add(new TrackingLog
            {
                PilgrimId = id,
                Latitude = lat,
                Longitude = lng,
                BatteryLevel = battery,
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }
    }

    public async Task<Pilgrim> CreatePilgrimAsync(Pilgrim pilgrim)
    {
        if (string.IsNullOrEmpty(pilgrim.UniqueToken))
        {
            pilgrim.UniqueToken = Guid.NewGuid().ToString("N");
        }

        if (string.IsNullOrEmpty(pilgrim.DisplayId))
        {
            var count = await _context.Pilgrims.CountAsync();
            pilgrim.DisplayId = $"HJ-2026-{1001 + count}";
        }
        
        pilgrim.CreatedAt = DateTime.UtcNow;
        _context.Pilgrims.Add(pilgrim);
        await _context.SaveChangesAsync();
        return pilgrim;
    }

    public async Task<bool> UpdatePilgrimAsync(Pilgrim pilgrim)
    {
        pilgrim.UpdatedAt = DateTime.UtcNow;
        _context.Pilgrims.Update(pilgrim);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeletePilgrimAsync(Guid id)
    {
        var pilgrim = await _context.Pilgrims.FindAsync(id);
        if (pilgrim == null) return false;

        _context.Pilgrims.Remove(pilgrim);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<string> GenerateNewQrTokenAsync(Guid pilgrimId)
    {
        var pilgrim = await _context.Pilgrims.FindAsync(pilgrimId);
        if (pilgrim == null) throw new Exception("Pilgrim not found");

        pilgrim.UniqueToken = Guid.NewGuid().ToString("N");
        await _context.SaveChangesAsync();
        return pilgrim.UniqueToken;
    }
}
