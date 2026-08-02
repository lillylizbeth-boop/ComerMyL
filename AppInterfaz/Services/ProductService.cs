using System.Collections.Generic;
using System.Linq;
using AppInterfaz.Models;

namespace AppInterfaz.Services
{
    public static class ProductService
    {
        private static readonly List<Product> _products = new()
        {
            new Product { Id = "p1", Name = "Producto A", Description = "Descripción A", Price = 9.99m },
            new Product { Id = "p2", Name = "Producto B", Description = "Descripción B", Price = 19.50m },
            new Product { Id = "p3", Name = "Producto C", Description = "Descripción C", Price = 5.25m }
        };

        public static IReadOnlyList<Product> Products => _products.AsReadOnly();

        public static void Add(Product p)
        {
            _products.Add(p);
        }

        public static void Update(Product p)
        {
            var idx = _products.FindIndex(x => x.Id == p.Id);
            if (idx >= 0) _products[idx] = p;
        }

        public static void Remove(string id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p != null) _products.Remove(p);
        }

        public static Product? GetById(string id) => _products.FirstOrDefault(x => x.Id == id);
    }
}
