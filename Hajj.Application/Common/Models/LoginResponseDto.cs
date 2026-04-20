namespace Hajj.Application.Common.Models;

public record LoginResponseDto(string Token, string Name, string Role, Guid? Id = null, string? DisplayId = null, string? GroupName = null, Guid? GroupId = null);
