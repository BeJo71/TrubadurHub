using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Slug { get; private set; } = "";
    public string Description { get; private set; } = "";
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string? ImageUrl { get; private set; }

    
    public Product(string name, string slug, decimal price, int stock, string? imageUrl = null, string? description = "")
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
        if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("Slug required");
        if (price < 0 || stock < 0) throw new ArgumentException("Invalid values");
        Name = name;
        Slug = slug;
        Price = price;
        Stock = stock;
        ImageUrl = imageUrl;
        Description = description ?? "";
    }

   
    private Product() { }

    public void Update(string name, string description, decimal price, int stock, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
        if (price < 0 || stock < 0) throw new ArgumentException("Invalid values");
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        ImageUrl = imageUrl;
    }

    public void Reserve(int qty)
    {
        if (qty <= 0) throw new ArgumentException("qty>0");
        if (qty > Stock) throw new InvalidOperationException("Insufficient stock");
        Stock -= qty;
    }

   
}

