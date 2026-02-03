using Application.Interfaces;
using Domain.Models;
using System.Collections.Concurrent;

namespace Infrastructure;

public sealed class InMemoryBookingRepository : IBookingRepository
{
    private readonly ConcurrentDictionary<int, BookingRequest> _store = new();
    private int _id;

    public Task<int> AddAsync(BookingRequest req, CancellationToken ct)
    {
        var id = Interlocked.Increment(ref _id);

        // OBS: bättre är att ha private set + EF / factory, men detta funkar för in-memory tester
        typeof(BookingRequest).GetProperty("Id")?.SetValue(req, id);

        _store[id] = req;
        return Task.FromResult(id);
    }

    public Task<IReadOnlyList<BookingRequest>> GetAllAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<BookingRequest>>(
            _store.Values.OrderBy(r => r.RequestedDateUtc).ToList());

    public Task<BookingRequest?> GetByIdAsync(int id, CancellationToken ct)
    {
        _store.TryGetValue(id, out var r);
        return Task.FromResult(r);
    }

    public Task MarkHandledAsync(int id, CancellationToken ct)
    {
        if (_store.TryGetValue(id, out var r))
            r.MarkHandled();

        return Task.CompletedTask;
    }

    public Task<bool> ExistsOnDateAsync(DateTime dateUtc, CancellationToken ct)
        => Task.FromResult(_store.Values.Any(r => r.RequestedDateUtc == dateUtc));

    // ✅ NY: interface kräver ListAsync
    public Task<IReadOnlyList<BookingRequest>> ListAsync(bool includeHandled, CancellationToken ct)
    {
        var q = _store.Values.AsEnumerable();

        if (!includeHandled)
            q = q.Where(x => !x.IsHandled);

        return Task.FromResult<IReadOnlyList<BookingRequest>>(
            q.OrderBy(x => x.RequestedDateUtc).ToList());
    }

    // ✅ NY: interface kräver DeleteAsync
    public Task DeleteAsync(int id, CancellationToken ct)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}

