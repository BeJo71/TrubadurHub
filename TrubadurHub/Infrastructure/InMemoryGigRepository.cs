using System.Collections.Concurrent;
using Application.Interfaces;
using Domain;

namespace Infrastructure;

public sealed class InMemoryGigRepository : IGigRepository
{
    private readonly ConcurrentDictionary<int, Gig> _store = new();
    private int _nextId = 1;

    public Task<int> AddAsync(Gig gig, CancellationToken ct)
    {
        var id = Interlocked.Increment(ref _nextId);
        typeof(Gig).GetProperty("Id")?.SetValue(gig, id);
        _store[id] = gig;
        return Task.FromResult(id);
    }

    public Task<IReadOnlyList<Gig>> GetUpcomingAsync(DateTime fromUtc, CancellationToken ct)
    {
        var list = _store.Values
            .Where(g => g.DateUtc >= fromUtc)
            .OrderBy(g => g.DateUtc)
            .ToList()
            .AsReadOnly();

        return Task.FromResult<IReadOnlyList<Gig>>(list);
    }

    public Task<Gig?> GetByIdAsync(int id, CancellationToken ct)
    {
        _store.TryGetValue(id, out var gig);
        return Task.FromResult(gig);
    }

    public Task DeleteAsync(int id, CancellationToken ct)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Gig gig, CancellationToken ct)
    {
        
        _store[gig.Id] = gig;
        return Task.CompletedTask;
    }
}
