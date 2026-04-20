using Google.Apis.Auth;
using Hajj.Application.Common.Interfaces;
using Hajj.Application.Common.Models;
using Hajj.Infrastructure.Identity;
using Hajj.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Hajj.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly HajjDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager, 
        HajjDbContext context, 
        IJwtService jwtService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _context = context;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginWithGoogleAsync(string googleToken)
    {
        try 
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new List<string> { _configuration["Authentication:Google:ClientId"] ?? "" }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(googleToken, settings);
            var email = payload.Email;

            // Role Distinction logic
            string role = "Guest";
            Guid? groupId = null;

            if (email.Equals("nabilalhasan25@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                role = "Admin";
            }
            else
            {
                var supervisor = await _context.Supervisors.FirstOrDefaultAsync(s => s.Email == email);
                if (supervisor != null)
                {
                    role = "Supervisor";
                    groupId = supervisor.GroupId;
                }
            }

            // Ensure user exists in Identity for token generation compatibility
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser { UserName = email, Email = email };
                await _userManager.CreateAsync(user);
            }

            var token = _jwtService.GenerateToken(user.Id, user.Email!, role, groupId);
            return new LoginResponseDto(token, payload.Name, role, null, null, null, groupId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"AuthService ERROR: {ex.Message}");
            if (ex.InnerException != null) Console.WriteLine($"Inner: {ex.InnerException.Message}");
            return null;
        }
    }

    public async Task<LoginResponseDto?> LoginPilgrimWithQrAsync(string qrToken)
    {
        var pilgrim = await _context.Pilgrims
            .Include(p => p.Group)
            .FirstOrDefaultAsync(p => p.UniqueToken == qrToken);

        if (pilgrim == null) return null;

        var token = _jwtService.GeneratePilgrimToken(pilgrim.Id, pilgrim.DisplayId);
        var groupNameFallback = pilgrim.Group?.Name ?? "غير محدد";
        return new LoginResponseDto(token, pilgrim.FullName, "Pilgrim", pilgrim.Id, pilgrim.DisplayId, groupNameFallback);
    }
}
