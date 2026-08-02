using System;
using Microsoft.Maui.Controls;
using AppInterfaz.Services;

namespace AppInterfaz.Views
{
    public partial class CartPage : ContentPage
    {
        public CartPage()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            CartCollection.ItemsSource = null;
            CartCollection.ItemsSource = CartService.Cart;
        }

        private async void OnFinalizeClicked(object sender, EventArgs e)
        {
            if (CartService.Cart.Count == 0)
            {
                await DisplayAlert("Carrito", "El carrito está vacío.", "OK");
                return;
            }

            CartService.FinalizePurchase();
            Refresh();
            await DisplayAlert("Compra", "Compra finalizada correctamente.", "OK");
        }
    }
}
