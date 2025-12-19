using Background_Stock_Checker___Logger.Models;
using System.Diagnostics;

namespace Background_Stock_Checker___Logger.Services
{
    public class StockService
    {
        private readonly List<Product> _products;
        private readonly object _locker = new object();

        public DateTime LastCheckTime { get; private set; }

        public delegate void LowStockDelegate(Product p);
        public LowStockDelegate? LowStockAlert;

        public StockService()
        {
            _products = new List<Product>()
            {
                new Product { Id = 1, Name="Laptop", Quantity=5 },
                new Product { Id = 2, Name="Mouse", Quantity=2 },
                new Product { Id = 3, Name="Keyboard", Quantity=10 }
            };
            LowStockAlert = (product) =>
            {
                Trace.WriteLine($"LOW STOCK => {product.Name} only {product.Quantity} left!");
            };
        }

        public List<Product> GetProducts()
        {
            lock (_locker)
            {
                return _products.ToList();
            }
        }

        public void CheckStock()
        {
            lock (_locker)
            {
                LastCheckTime = DateTime.Now;

                foreach (var p in _products)
                {
                    if (p.Quantity < 3)
                    {
                        LowStockAlert?.Invoke(p);
                    }
                }
            }
        }
    }
}
