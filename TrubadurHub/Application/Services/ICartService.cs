namespace Application.Services;
using Application.DTOs;
using Application.Interfaces;
using Domain.Models;

public sealed class InMemoryCartService : ICartService
{
    private readonly Dictionary<int, int> _lines = new(); 
    private readonly IProductRepository _products;
    public InMemoryCartService(IProductRepository products) => _products = products;

    public async Task AddAsync(int productId, int qty, CancellationToken ct)
    {
        if (qty <= 0) qty = 1;
        _lines[productId] = _lines.TryGetValue(productId, out var q) ? q + qty : qty;
        await Task.CompletedTask;
    }
    public Task RemoveAsync(int productId, CancellationToken ct) { _lines.Remove(productId); return Task.CompletedTask; }
    public Task ClearAsync(CancellationToken ct) { _lines.Clear(); return Task.CompletedTask; }

    public async Task<CartDto> GetAsync(CancellationToken ct)
    {
        var items = new List<CartItemDto>();
        foreach (var kv in _lines)
        {
            var p = await _products.GetByIdAsync(kv.Key, ct);
            if (p is null) continue;
            items.Add(new CartItemDto(p.Id, p.Name, p.Price, kv.Value));
        }
        return new CartDto(items);
    }
}

public sealed class CheckoutService : ICheckoutService
{
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;
    private readonly ICartService _cart;
    private readonly Application.Interfaces.IBookingNotifier _notifier; 

    public CheckoutService(IProductRepository products, IOrderRepository orders, ICartService cart, Application.Interfaces.IBookingNotifier notifier)
    { _products = products; _orders = orders; _cart = cart; _notifier = notifier; }

    public async Task<int> CheckoutAsync(string email, string name, string address, CancellationToken ct)
    {
        var cart = await _cart.GetAsync(ct);
        if (cart.Items.Count == 0) throw new InvalidOperationException("Cart empty");

        // Sänk lager
        foreach (var it in cart.Items)
        {
            var p = await _products.GetByIdAsync(it.ProductId, ct) ?? throw new KeyNotFoundException();
            p.Reserve(it.Quantity); // kastar om ej lager
            await _products.UpdateAsync(p, ct);
        }

        var order = new Domain.Models.Order(email, name, address);
        foreach (var it in cart.Items)
            order.AddItem(it.ProductId, it.Name, it.UnitPrice, it.Quantity);

        var orderId = await _orders.AddAsync(order, ct);
        await _cart.ClearAsync(ct);

        // Skicka enkel bekräftelse
        await _notifier.SendAsync($"Order #{orderId}", $"Tack {name}!\nTotalt: {order.Total:C}", ct);

        return orderId;
    }

    Task<CheckoutReceiptDto> ICheckoutService.CheckoutAsync(string email, string name, string address, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
