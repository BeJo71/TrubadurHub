
using Application.Interfaces;
using Domain;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfBookingRepository : IBookingRepository
{
    private readonly AppDbContext _db;
    public EfBookingRepository(AppDbContext db) => _db = db;

    public async Task<int> AddAsync(BookingRequest req, CancellationToken ct)
    {
        _db.Bookings.Add(req);
        await _db.SaveChangesAsync(ct);
        return req.Id;
    }

    public async Task<IReadOnlyList<BookingRequest>> GetAllAsync(CancellationToken ct) =>
        await _db.Bookings
                 .OrderBy(b => b.RequestedDateUtc)
                 .ToListAsync(ct);

    public Task<BookingRequest?> GetByIdAsync(int id, CancellationToken ct) =>
        _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task MarkHandledAsync(int id, CancellationToken ct)
    {
        var entity = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (entity is null) return;
        entity.MarkHandled();
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsOnDateAsync(DateTime dateUtc, CancellationToken ct)
        => _db.Bookings.AnyAsync(b => b.RequestedDateUtc == dateUtc, ct);

    public async Task<IReadOnlyList<BookingRequest>> ListAsync(bool includeHandled, CancellationToken ct)
    {
        var q = _db.Bookings.AsQueryable();
        if (!includeHandled)
            q = q.Where(x => !x.IsHandled);

        return await q
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.Bookings.FindAsync(new object[] { id }, ct);
        if (entity is null) return;
        _db.Bookings.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }


}
