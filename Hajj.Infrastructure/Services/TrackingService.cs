using Hajj.Application.Common.Interfaces;
using Hajj.Domain.Entities;
using Hajj.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hajj.Infrastructure.Services;

public class TrackingService : ITrackingService
{
    private readonly HajjDbContext _context;

    public TrackingService(HajjDbContext context)
    {
        _context = context;
    }

    public async Task<bool> LogLocationAsync(TrackingLog log)
    {
        log.Timestamp = DateTime.UtcNow;
        _context.TrackingLogs.Add(log);
        
        // Update pilgrim current status if it's SOS
        var pilgrim = await _context.Pilgrims.FindAsync(log.PilgrimId);
        if (pilgrim != null)
        {
            pilgrim.CurrentStatus = log.StatusAtTime;
            pilgrim.UpdatedAt = DateTime.UtcNow;
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<TrackingLog>> GetPilgrimHistoryAsync(Guid pilgrimId, DateTime? from = null)
    {
        var query = _context.TrackingLogs
            .Where(t => t.PilgrimId == pilgrimId);

        if (from.HasValue)
        {
            query = query.Where(t => t.Timestamp >= from.Value);
        }

        return await query.OrderByDescending(t => t.Timestamp).ToListAsync();
    }

    public async Task<TrackingLog?> GetLatestLocationAsync(Guid pilgrimId)
    {
        return await _context.TrackingLogs
            .Where(t => t.PilgrimId == pilgrimId)
            .OrderByDescending(t => t.Timestamp)
            .FirstOrDefaultAsync();
    }
}
