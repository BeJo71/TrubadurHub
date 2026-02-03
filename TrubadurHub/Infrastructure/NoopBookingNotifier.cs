using Application.Interfaces;
using Domain.Models;

namespace Infrastructure;

public sealed class NoopBookingNotifier : IBookingNotifier
{
    public Task NotifyAsync(BookingRequest req, CancellationToken ct)
        => Task.CompletedTask;

    public Task SendAsync(string subject, string body, CancellationToken ct)
        => Task.CompletedTask;

    
}

