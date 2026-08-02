using System.Collections.Generic;
using System.Linq;
using AppInterfaz.Models;

namespace AppInterfaz.Services
{
    public static class CartService
    {
        private static readonly List<Product> _cart = new();
        private static readonly List<List<Product>> _orders = new();

        public static IReadOnlyList<Product> Cart => _cart.AsReadOnly();
        public static IReadOnlyList<List<Product>> Orders => _orders.AsReadOnly();

        public static void AddToCart(Product p)
        {
            _cart.Add(p);
        }

        public static void RemoveFromCart(Product p)
        {
            _cart.Remove(p);
        }

        public static void ClearCart()
        {
            _cart.Clear();
        }

        public static void FinalizePurchase()
        {
            if (_cart.Any())
            {
                _orders.Add(new List<Product>(_cart));
                _cart.Clear();
            }
        }
    }
}
