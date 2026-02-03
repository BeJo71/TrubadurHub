using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task<Product?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<int> AddAsync(Product p, CancellationToken ct);
    Task UpdateAsync(Product p, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}

public interface ICartService
{
    Task AddAsync(int productId, int qty, CancellationToken ct);
    Task RemoveAsync(int productId, CancellationToken ct);
    Task ClearAsync(CancellationToken ct);
    Task<CartDto> GetAsync(CancellationToken ct);
}

public record CartItemDto(int ProductId, string Name, decimal UnitPrice, int Quantity);
public record CartDto(IReadOnlyList<CartItemDto> Items)
{
    public decimal Total => Items.Sum(x => x.UnitPrice * x.Quantity);
}

