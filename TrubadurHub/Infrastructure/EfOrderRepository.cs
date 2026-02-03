using Application.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public EfOrderRepository(AppDbContext db) => _db = db;

    public async Task<int> AddAsync(Order order, CancellationToken ct)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);
        return order.Id;
    }

    public Task<Order?> GetByIdAsync(int id, CancellationToken ct) =>
        _db.Orders
           .Include(o => o.Items)
           .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct) =>
        await _db.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.Id)
            .ToListAsync(ct);
}
