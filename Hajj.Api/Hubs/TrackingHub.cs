using Microsoft.AspNetCore.SignalR;
using Hajj.Application.Common.Interfaces;
using Hajj.Domain.Entities;

namespace Hajj.Api.Hubs;

public class TrackingHub : Hub
{
    private readonly IPilgrimService _pilgrimService;

    public TrackingHub(IPilgrimService pilgrimService)
    {
        _pilgrimService = pilgrimService;
    }

    // Called by Mobile Apps to send location
    public async Task UpdateLocation(string pilgrimId, double lat, double lng, int battery)
    {
        Console.WriteLine($"[SignalR] Received location for {pilgrimId}: {lat}, {lng} (Battery: {battery}%)");
        // Update DB
        var id = Guid.Parse(pilgrimId);
        await _pilgrimService.UpdatePilgrimLocationAsync(id, lat, lng, battery);

        // Broadcast to Admins/Supervisors
        await Clients.Others.SendAsync("LocationUpdated", pilgrimId, lat, lng, battery);
    }

    // Called by Admin to change tracking interval globally or per group
    public async Task UpdateTrackingFrequency(int seconds)
    {
        await Clients.All.SendAsync("FrequencyChanged", seconds);
    }

    public override async Task OnConnectedAsync()
    {
        // Log connection for debugging
        var userId = Context.UserIdentifier;
        Console.WriteLine($"[SignalR] Client Connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }
}
