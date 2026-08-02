using Microsoft.Maui.Controls;
using AppInterfaz.Services;

namespace AppInterfaz.Views
{
    public partial class HistoryPage : ContentPage
    {
        public HistoryPage()
        {
            InitializeComponent();
            OrdersCollection.ItemsSource = CartService.Orders;
        }
    }
}
