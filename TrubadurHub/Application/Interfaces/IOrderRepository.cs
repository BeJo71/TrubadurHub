using Domain.Models;

namespace Application.Interfaces;

public interface IOrderRepository
{
    Task<int> AddAsync(Order order, CancellationToken ct);
    Task<Order?> GetByIdAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct);
}

