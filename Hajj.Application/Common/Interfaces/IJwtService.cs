namespace Hajj.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string role, Guid? groupId = null);
    string GeneratePilgrimToken(Guid pilgrimId, string displayId);
}
