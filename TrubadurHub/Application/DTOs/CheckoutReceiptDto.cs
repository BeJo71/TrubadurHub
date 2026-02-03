
namespace Application.DTOs;

public sealed record ReceiptLineDto(
    int ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed record CheckoutReceiptDto(
    int OrderId,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    decimal Subtotal,
    decimal Shipping,
    decimal Total,
    IReadOnlyList<ReceiptLineDto> Lines);
