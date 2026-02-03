using Application.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfNewsRepository : INewsRepository
{
    private readonly AppDbContext _db;
    public EfNewsRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<NewsPosts>> ListAsync(bool includeUnpublished, CancellationToken ct)
    {
        var q = _db.NewsPosts.AsQueryable();
        if (!includeUnpublished)
            q = q.Where(x => x.IsPublished);

        return await q.OrderByDescending(x => x.PublishedUtc).ToListAsync(ct);
    }

    public Task<NewsPosts?> GetByIdAsync(int id, CancellationToken ct)
        => _db.NewsPosts.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<NewsPosts?> GetBySlugAsync(string slug, CancellationToken ct)
        => _db.NewsPosts.FirstOrDefaultAsync(x => x.Slug == slug, ct);

    public async Task<int> AddAsync(NewsPosts post, CancellationToken ct)
    {
        _db.NewsPosts.Add(post);
        await _db.SaveChangesAsync(ct);
        return post.Id;
    }

    public async Task UpdateAsync(NewsPosts post, CancellationToken ct)
    {
        _db.NewsPosts.Update(post);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.NewsPosts.FindAsync(new object[] { id }, ct);
        if (entity is null) return;
        _db.NewsPosts.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
