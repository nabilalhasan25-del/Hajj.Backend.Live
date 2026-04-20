using Hajj.Application.Common.Interfaces;
using Hajj.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hajj.Api.Controllers;
 
public record GoogleLoginRequest(string GoogleToken);
public record QrLoginRequest(string QrToken);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login/google")]
    public async Task<ActionResult<LoginResponseDto>> AdminLogin([FromBody] GoogleLoginRequest request)
    {
        var result = await _authService.LoginWithGoogleAsync(request.GoogleToken);
        if (result == null)
            return Unauthorized(new { message = "فشل تسجيل الدخول عبر جوجل" });

        return Ok(result);
    }

    [HttpPost("login/qr")]
    public async Task<ActionResult<LoginResponseDto>> PilgrimLogin([FromBody] QrLoginRequest request)
    {
        var result = await _authService.LoginPilgrimWithQrAsync(request.QrToken);
        if (result == null)
            return Unauthorized(new { message = "رمز QR غير صالح أو منتهي الصلاحية" });

        return Ok(result);
    }
}
