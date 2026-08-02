using System;
using Microsoft.Maui.Controls;

namespace AppInterfaz.Views
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnStartClicked(object sender, EventArgs e)
        {
            // Navegar a la página de login
            await Shell.Current.Navigation.PushAsync(new LoginPage());
        }
    }
}
