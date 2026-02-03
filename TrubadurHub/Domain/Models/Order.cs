using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class Order
    {
        public int Id { get; private set; }
        public DateTime CreatedUtc { get; private set; } = DateTime.UtcNow;

        public string CustomerEmail { get; private set; } = "";
        public string CustomerName { get; private set; } = "";
        public string ShippingAddress { get; private set; } = "";

        public decimal ShippingCost { get; private set; }
        public decimal GrandTotal { get; private set; }

        public decimal Total { get; private set; }



        public List<OrderItem> Items { get; private set; } = new();

        private Order() { } // För EF

        public Order(string email, string name, string address)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email required");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Address required");

            CustomerEmail = email;
            CustomerName = name;
            ShippingAddress = address;
        }

        public void AddItem(int productId, string name, decimal unitPrice, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Quantity > 0");
            Items.Add(new OrderItem(productId, name, unitPrice, qty));
            Recalc();
        }

        private void Recalc()
        {
            Total = Items.Sum(i => i.UnitPrice * i.Quantity);
            GrandTotal = Total + ShippingCost;
        }

        public void SetShipping(decimal shipping)
        {
            if (shipping < 0) throw new ArgumentException("shipping >= 0");
            ShippingCost = shipping;
            Recalc();
        }
    }

   
}
