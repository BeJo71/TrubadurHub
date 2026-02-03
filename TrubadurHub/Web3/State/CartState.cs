using System.Linq;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Web3.State;

    public sealed class CartState
    {
        private const string Key = "cart";
        private readonly ProtectedSessionStorage _storage;

        public Guid InstanceId { get; } = Guid.NewGuid();


        private readonly List<CartLine> _lines = new();
        private bool _loaded;

        public event Action? Changed;

        private void NotifyChanged()
        => Changed?.Invoke();

    public CartState(ProtectedSessionStorage storage)
            => _storage = storage;

        public IReadOnlyList<CartLine> Lines => _lines;
    public int ItemCount => _lines.Sum(l => l.Quantity);
    public decimal Total => _lines.Sum(l => l.UnitPrice * l.Quantity);

        public async Task EnsureLoadedAsync()
        {
            if (_loaded) return;

            try
            {
                var result = await _storage.GetAsync<List<CartLine>>(Key);
                _loaded = true;

                if (result.Success && result.Value is not null)
                {
                    _lines.Clear();
                    _lines.AddRange(result.Value);
                }
            }
            catch (InvalidOperationException)
            {
                
            }
        }


        private ValueTask SaveAsync()
        => _storage.SetAsync(Key, _lines);

        public async Task AddAsync(int productId, string name, decimal unitPrice, int qty = 1)
        {
            await EnsureLoadedAsync();

            if (qty <= 0) qty = 1;

            var existing = _lines.FirstOrDefault(l => l.ProductId == productId);
            if (existing is null)
                _lines.Add(new CartLine { ProductId = productId, Name = name, UnitPrice = unitPrice, Quantity = qty });
            else
                existing.Quantity += qty;

            await SaveAsync();
            NotifyChanged();
    }

        public async Task RemoveAsync(int productId)
        {
            await EnsureLoadedAsync();
            _lines.RemoveAll(l => l.ProductId == productId);
            await SaveAsync();
            NotifyChanged();
    }



        public async Task ClearAsync()
        {
            await EnsureLoadedAsync();
            _lines.Clear();
            await SaveAsync();
            NotifyChanged();
    }

        public sealed class CartLine
        {
            public int ProductId { get; set; }
            public string Name { get; set; } = "";
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }

        

    }


