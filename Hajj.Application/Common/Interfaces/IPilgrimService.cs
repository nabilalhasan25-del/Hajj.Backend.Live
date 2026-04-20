using Hajj.Domain.Entities;

namespace Hajj.Application.Common.Interfaces;

public interface IPilgrimService
{
    Task<IEnumerable<Pilgrim>> GetAllPilgrimsAsync(Guid? groupId = null, int skip = 0, int take = 20);
    Task<Pilgrim?> GetPilgrimByIdAsync(Guid id);
    Task UpdatePilgrimLocationAsync(Guid id, double lat, double lng, int battery);
    Task<Pilgrim> CreatePilgrimAsync(Pilgrim pilgrim);
    Task<bool> UpdatePilgrimAsync(Pilgrim pilgrim);
    Task<bool> DeletePilgrimAsync(Guid id);
    Task<string> GenerateNewQrTokenAsync(Guid pilgrimId);
}
