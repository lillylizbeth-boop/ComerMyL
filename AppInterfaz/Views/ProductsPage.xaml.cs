using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using AppInterfaz.Models;
using AppInterfaz.Services;

namespace AppInterfaz.Views
{
    public partial class ProductsPage : ContentPage
    {
        public ProductsPage()
        {
            InitializeComponent();

            var products = new List<Product>
            {
                new Product { Id = "p1", Name = "Producto A", Description = "Descripción A", Price = 9.99m },
                new Product { Id = "p2", Name = "Producto B", Description = "Descripción B", Price = 19.50m },
                new Product { Id = "p3", Name = "Producto C", Description = "Descripción C", Price = 5.25m }
            };

            ProductsCollection.ItemsSource = products;
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product p)
            {
                CartService.AddToCart(p);
                DisplayAlert("Carrito", $"{p.Name} agregado al carrito.", "OK");
            }
        }
    }
}
