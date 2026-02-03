using Application.Interfaces;
using Domain.Models;

namespace Infrastructure;

public sealed class ConsoleBookingNotifier : IBookingNotifier
{
    public Task NotifyAsync(BookingRequest req, CancellationToken ct)
        => SendAsync(
            "Ny bokningsförfrågan",
            $"Namn: {req.ContactName}\n" +
            $"Email: {req.Email}\n" +
            $"Datum: {req.RequestedDateUtc:u}\n\n" +
            $"Meddelande:\n{req.Message}",
            ct
        );

    public Task SendAsync(string subject, string body, CancellationToken ct)
    {
        Console.WriteLine("================================");
        Console.WriteLine(subject);
        Console.WriteLine(body);
        Console.WriteLine("================================");
        return Task.CompletedTask;
    }
}
