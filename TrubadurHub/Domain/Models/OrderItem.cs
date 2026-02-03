using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class OrderItem
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public string Name { get; private set; } = "";
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        private OrderItem() { } 

        public OrderItem(int productId, string name, decimal unitPrice, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Quantity > 0");
            ProductId = productId;
            Name = name;
            UnitPrice = unitPrice;
            Quantity = qty;
        }
    }
}
