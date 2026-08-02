using System;
using System.Collections.Generic;
using System.Linq;
using AppInterfaz.Models;
using AppInterfaz.Services;
using Microsoft.Maui.Controls;

namespace AppInterfaz.Views
{
    // Se usa AppInterfaz.Models.AppUser y UserService para centralizar usuarios

    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var user = UserService.Authenticate(UsernameEntry.Text ?? string.Empty, PasswordEntry.Text ?? string.Empty);
            if (user is null)
            {
                MessageLabel.Text = "Credenciales incorrectas";
                MessageLabel.IsVisible = true;
                return;
            }

            // Navegar al menú principal pasando usuario y rol
            await Shell.Current.Navigation.PushAsync(new MainMenuPage(user.Username, user.Role));
        }
    }
}
