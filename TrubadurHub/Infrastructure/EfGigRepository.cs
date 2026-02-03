using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfGigRepository : IGigRepository
{
    private readonly AppDbContext _db;
    public EfGigRepository(AppDbContext db) => _db = db;

    public async Task<int> AddAsync(Gig gig, CancellationToken ct)
    {
        _db.Gigs.Add(gig);
        await _db.SaveChangesAsync(ct);
        return gig.Id;
    }

    public async Task<IReadOnlyList<Gig>> GetUpcomingAsync(DateTime fromUtc, CancellationToken ct)
        => await _db.Gigs.Where(g => g.DateUtc >= fromUtc)
                         .OrderBy(g => g.DateUtc)
                         .ToListAsync(ct);

    public Task<Gig?> GetByIdAsync(int id, CancellationToken ct)
        => _db.Gigs.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.Gigs.FindAsync([id], ct);
        if (entity is null) return;
        _db.Gigs.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Gig gig, CancellationToken ct)
    {
        _db.Gigs.Update(gig);
        await _db.SaveChangesAsync(ct);
    }
}

