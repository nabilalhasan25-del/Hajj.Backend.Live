using Hajj.Application.Common.Models;

namespace Hajj.Application.Common.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginWithGoogleAsync(string googleToken);
    Task<LoginResponseDto?> LoginPilgrimWithQrAsync(string qrToken);
}
