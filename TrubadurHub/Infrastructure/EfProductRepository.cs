using Application.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public EfProductRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct) =>
        await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct) =>
        _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetBySlugAsync(string slug, CancellationToken ct) =>
        _db.Products.FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public async Task<int> AddAsync(Product p, CancellationToken ct)
    {
        _db.Products.Add(p);
        await _db.SaveChangesAsync(ct);
        return p.Id;
    }

    public async Task UpdateAsync(Product p, CancellationToken ct)
    {
        _db.Products.Update(p);
        await _db.SaveChangesAsync(ct);
    }

    // Added: delete by id to satisfy interface
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var p = await _db.Products.FindAsync(new object[] { id }, ct);
        if (p is null) return;
        _db.Products.Remove(p);
        await _db.SaveChangesAsync(ct);
    }


}

