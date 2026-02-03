using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain;

namespace Application.Services
{
    public sealed class GigService : IGigService
    {
        private readonly IGigRepository _repo;
        public GigService(IGigRepository repo) => _repo = repo;

        public async Task<int> CreateAsync(GigCreateDto dto, CancellationToken ct)
        {
            if (dto.DateUtc <= DateTime.UtcNow)
                throw new ArgumentException("Date must be in the future");
            if (string.IsNullOrWhiteSpace(dto.Venue))
                throw new ArgumentException("Venue is required", nameof(dto.Venue));
            if (string.IsNullOrWhiteSpace(dto.City))
                throw new ArgumentException("City is required", nameof(dto.City));
            if (dto.Description?.Length > 500)
                throw new ArgumentException("Description max length is 500", nameof(dto.Description));

            var gig = new Gig(dto.DateUtc, dto.Venue, dto.City, dto.Description);
            return await _repo.AddAsync(gig, ct);
        }

        public async Task<IReadOnlyList<Gig>> UpcomingAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var all = await _repo.GetUpcomingAsync(now.AddYears(-100), ct);
            return all.Where(g => g.DateUtc >= now)
                      .OrderBy(g => g.DateUtc)
                      .ToList();
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var gig = await _repo.GetByIdAsync(id, ct);
            if (gig is null) throw new KeyNotFoundException($"Gig {id} not found");
            await _repo.DeleteAsync(id, ct);
        }

        // signaturen måste matcha interfacet
        public async Task UpdateAsync(int id, GigCreateDto dto, CancellationToken ct)
        {
            var existing = await _repo.GetByIdAsync(id, ct);
            if (existing is null)
                throw new KeyNotFoundException($"Gig {id} not found");

            if (dto.DateUtc <= DateTime.UtcNow)
                throw new ArgumentException("Date must be in the future");
            if (string.IsNullOrWhiteSpace(dto.Venue))
                throw new ArgumentException("Venue is required", nameof(dto.Venue));
            if (string.IsNullOrWhiteSpace(dto.City))
                throw new ArgumentException("City is required", nameof(dto.City));
            if (dto.Description?.Length > 500)
                throw new ArgumentException("Description max length is 500", nameof(dto.Description));

            // skapa en uppdaterad instans och be repo spara den
            var updated = new Gig(dto.DateUtc, dto.Venue, dto.City, dto.Description);
            typeof(Gig).GetProperty("Id")?.SetValue(updated, id); // behåll id i minnet för test

            await _repo.UpdateAsync(updated, ct);
        }
    }
}
