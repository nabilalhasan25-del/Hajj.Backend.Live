using Hajj.Domain.Entities;

namespace Hajj.Application.Common.Interfaces;

public interface ITrackingService
{
    Task<bool> LogLocationAsync(TrackingLog log);
    Task<IEnumerable<TrackingLog>> GetPilgrimHistoryAsync(Guid pilgrimId, DateTime? from = null);
    Task<TrackingLog?> GetLatestLocationAsync(Guid pilgrimId);
}
