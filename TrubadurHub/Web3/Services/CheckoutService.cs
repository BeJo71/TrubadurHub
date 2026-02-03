using System.Text;
using Application.DTOs;
using Application.Interfaces;
using Domain.Models;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Web3.State;

namespace Web3.Services;

public sealed class CheckoutService : ICheckoutService
{
    private readonly AppDbContext _db;
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;
    private readonly CartState _cart;
    private readonly IBookingNotifier _notifier;
    private readonly IStockBroadcaster _stock;

    public CheckoutService(
        AppDbContext db,
        IProductRepository products,
        IOrderRepository orders,
        CartState cart,
        IBookingNotifier notifier,
        IStockBroadcaster stock)
    {
        _db = db;
        _products = products;
        _orders = orders;
        _cart = cart;
        _notifier = notifier;
        _stock = stock;
    }

    public async Task<CheckoutReceiptDto> CheckoutAsync(string email, string name, string address, CancellationToken ct)
    {
        await _cart.EnsureLoadedAsync();
        if (_cart.Lines.Count == 0)
            throw new InvalidOperationException("Cart empty");

        // Bygg receipt-rader från kundkorgen (så kvittot matchar exakt vad kunden såg)
        var lines = _cart.Lines
            .Select(l => new ReceiptLineDto(l.ProductId, l.Name, l.UnitPrice, l.Quantity))
            .ToList();

        var subtotal = lines.Sum(x => x.LineTotal);
        var shipping = subtotal >= 500m ? 0m : 49m; // demo-regel
        var total = subtotal + shipping;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        // 1) reservera lager + broadcast
        foreach (var line in _cart.Lines)
        {
            var p = await _products.GetByIdAsync(line.ProductId, ct)
                ?? throw new KeyNotFoundException($"Product {line.ProductId} not found");

            p.Reserve(line.Quantity);
            await _products.UpdateAsync(p, ct);

            // uppdatera live-stock för alla
            await _stock.BroadcastAsync(new[]
            {
                new StockUpdate(p.Id, p.Stock)
            }, ct);
        }

        // 2) skapa order
        var order = new Order(email, name, address);
        foreach (var l in _cart.Lines)
            order.AddItem(l.ProductId, l.Name, l.UnitPrice, l.Quantity);

        var orderId = await _orders.AddAsync(order, ct);

        // 3) clear cart
        await _cart.ClearAsync();

        await tx.CommitAsync(ct);

        // 4) Bygg kvitto-objekt (UI + notifier ska använda samma data)
        var receipt = new CheckoutReceiptDto(
            OrderId: orderId,
            CustomerName: name,
            CustomerEmail: email,
            ShippingAddress: address,
            Subtotal: subtotal,
            Shipping: shipping,
            Total: total,
            Lines: lines);

        // 5) “bekräftelse” till console/admin (samma som kunden ser)
        await _notifier.SendAsync(
            subject: $"Orderbekräftelse #{receipt.OrderId}",
            body: BuildReceiptText(receipt),
            ct: ct);

        return receipt;
    }

    private static string BuildReceiptText(CheckoutReceiptDto r)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Order #{r.OrderId}");
        sb.AppendLine($"Namn: {r.CustomerName}");
        sb.AppendLine($"Email: {r.CustomerEmail}");
        sb.AppendLine($"Adress: {r.ShippingAddress}");
        sb.AppendLine();
        sb.AppendLine("Rader:");

        foreach (var l in r.Lines)
            sb.AppendLine($"- {l.Name} x{l.Quantity} á {l.UnitPrice:C} = {l.LineTotal:C}");

        sb.AppendLine();
        sb.AppendLine($"Delsumma: {r.Subtotal:C}");
        sb.AppendLine($"Frakt:    {r.Shipping:C}");
        sb.AppendLine($"Totalt:   {r.Total:C}");
        sb.AppendLine();
        sb.AppendLine("(Demo: ingen betalning sker.)");

        return sb.ToString();
    }
}




