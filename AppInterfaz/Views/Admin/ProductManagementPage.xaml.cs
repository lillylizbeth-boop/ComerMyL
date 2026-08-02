using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using AppInterfaz.Models;
using AppInterfaz.Services;

namespace AppInterfaz.Views.Admin
{
    public partial class ProductManagementPage : ContentPage
    {
        public ProductManagementPage()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            ProductsList.ItemsSource = null;
            ProductsList.ItemsSource = ProductService.Products;
        }

        private void OnAddOrUpdate(object sender, EventArgs e)
        {
            var id = IdEntry.Text?.Trim();
            var name = NameEntry.Text?.Trim();
            var priceText = PriceEntry.Text?.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceText))
            {
                DisplayAlert("Error", "Complete Id, Nombre y Precio.", "OK");
                return;
            }

            if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            {
                DisplayAlert("Error", "Precio inválido.", "OK");
                return;
            }

            var existing = ProductService.GetById(id);
            var p = new Product { Id = id, Name = name, Price = price, Description = string.Empty };
            if (existing is null)
                ProductService.Add(p);
            else
                ProductService.Update(p);

            IdEntry.Text = NameEntry.Text = PriceEntry.Text = string.Empty;
            Refresh();
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string id)
            {
                ProductService.Remove(id);
                Refresh();
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0 && e.CurrentSelection[0] is Product p)
            {
                IdEntry.Text = p.Id;
                NameEntry.Text = p.Name;
                PriceEntry.Text = p.Price.ToString(CultureInfo.InvariantCulture);
            }
        }
    }
}
