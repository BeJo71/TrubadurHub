
using System.Text.RegularExpressions;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using Domain.Models;

namespace Application.Services
{
    public interface IBookingService
    {
        Task<int> CreateAsync(BookingCreateDto dto, CancellationToken ct);
        Task<IReadOnlyList<BookingRequest>> ListAsync(CancellationToken ct);
        Task MarkHandledAsync(int id, CancellationToken ct);
    }

    public sealed class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        private readonly IBookingNotifier _notifier;
        public BookingService(IBookingRepository repo, IBookingNotifier notifier) { _repo = repo; _notifier = notifier; }

        public async Task<int> CreateAsync(BookingCreateDto dto, CancellationToken ct)
        {
            if (dto.RequestedDateUtc <= DateTime.UtcNow) throw new ArgumentException("Date must be in the future");
            if (string.IsNullOrWhiteSpace(dto.ContactName)) throw new ArgumentException("ContactName required");
            if (!IsValidEmail(dto.Email)) throw new ArgumentException("Email invalid");

            var req = new BookingRequest(dto.ContactName, dto.Email, dto.Message, dto.RequestedDateUtc);
            var id = await _repo.AddAsync(req, ct);
            await _notifier.SendAsync("Ny bokningsförfrågan", $"{dto.ContactName} {dto.Email} {dto.RequestedDateUtc:u}", ct);
            return id;
        }

        public Task<IReadOnlyList<BookingRequest>> ListAsync(CancellationToken ct) => _repo.GetAllAsync(ct);

        public async Task MarkHandledAsync(int id, CancellationToken ct)
        {
            var r = await _repo.GetByIdAsync(id, ct);
            if (r is null) throw new KeyNotFoundException($"Booking {id} not found");
            await _repo.MarkHandledAsync(id, ct);
        }

        private static bool IsValidEmail(string email) =>
            Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
