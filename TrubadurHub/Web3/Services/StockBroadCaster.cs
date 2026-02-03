using Application.DTOs;
using Microsoft.AspNetCore.SignalR;
using Web3.Hubs;

namespace Web3.Services;

public interface IStockBroadcaster
{
    Task BroadcastAsync(IEnumerable<StockUpdate> updates, CancellationToken ct);
}

public sealed class StockBroadcaster : IStockBroadcaster
{
    private readonly IHubContext<StockHub> _hub;

    public StockBroadcaster(IHubContext<StockHub> hub)
    {
        _hub = hub;
    }

    public Task BroadcastAsync(IEnumerable<StockUpdate> updates, CancellationToken ct)
        => _hub.Clients.All.SendAsync("stockUpdated", updates.ToArray(), ct);
}
