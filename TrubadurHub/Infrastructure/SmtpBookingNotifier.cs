using System.Net.Mail;
using Application.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Options;

namespace Infrastructure;

public sealed class SmtpBookingNotifier : IBookingNotifier
{
    private readonly EmailSettings _cfg;
    private readonly ISmtpClientFactory _factory;

    public SmtpBookingNotifier(IOptions<EmailSettings> cfg, ISmtpClientFactory factory)
    {
        _cfg = cfg.Value;
        _factory = factory;
    }

   
    public Task NotifyAsync(BookingRequest req, CancellationToken ct)
    {
        var subject = $"Ny bokningsförfrågan: {req.ContactName}";
        var body =
$@"Ny bokningsförfrågan

Namn: {req.ContactName}
Email: {req.Email}
Önskat datum (UTC): {req.RequestedDateUtc:yyyy-MM-dd HH:mm}

Meddelande:
{req.Message}";

        return SendAsync(subject, body, ct);
    }

    public Task SendAsync(string subject, string body, CancellationToken ct)
    {
        using var msg = new MailMessage(_cfg.From, _cfg.To, subject, body);
        using var client = _factory.Create();

        
        client.Send(msg);

        return Task.CompletedTask;
    }
}


