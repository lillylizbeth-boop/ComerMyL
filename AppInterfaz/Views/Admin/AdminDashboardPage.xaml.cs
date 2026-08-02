using System;
using Microsoft.Maui.Controls;
using AppInterfaz.Services;

namespace AppInterfaz.Views.Admin
{
    public partial class AdminDashboardPage : ContentPage
    {
        public AdminDashboardPage()
        {
            InitializeComponent();
            UsersCountLabel.Text = $"Usuarios totales: {UserService.CountUsers()}";
        }

        private async void OnManageProducts(object sender, EventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(new ProductManagementPage());
        }

        private async void OnManageStaff(object sender, EventArgs e)
        {
            await Shell.Current.Navigation.PushAsync(new StaffManagementPage());
        }
    }
}
