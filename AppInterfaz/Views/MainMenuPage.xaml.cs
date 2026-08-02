using System;
using Microsoft.Maui.Controls;

namespace AppInterfaz.Views
{
    public partial class MainMenuPage : ContentPage
    {
        private readonly string _username;
        private readonly string _role;

        public MainMenuPage(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            WelcomeLabel.Text = $"Bienvenido: {_username} ({_role})";

            // Mostrar acciones según rol: si no es cliente, ocultar el menú de cliente
            BtnProducts.IsVisible = _role == "Cliente" || _role == "Administrador" || _role == "Personal";
            BtnAccount.IsVisible = true;
            BtnCart.IsVisible = _role == "Cliente" || _role == "Administrador" || _role == "Personal";
            BtnHistory.IsVisible = true;
        }

        private void ShowPage(ContentPage page)
        {
            if (page == null) return;

            // Insertar el contenido de la página seleccionada dentro del frame
            RightContentFrame.Content = page.Content;
            BtnBack.IsVisible = true;
        }

        private void ClearRightContent()
        {
            RightContentFrame.Content = null;
            BtnBack.IsVisible = false;
        }

        private void OnProductsClicked(object sender, EventArgs e)
        {
            var page = new ProductsPage();
            ShowPage(page);
        }

        private void OnAccountClicked(object sender, EventArgs e)
        {
            var page = new AccountPage(_username, _role);
            ShowPage(page);
        }

        private void OnCartClicked(object sender, EventArgs e)
        {
            var page = new CartPage();
            ShowPage(page);
        }

        private void OnHistoryClicked(object sender, EventArgs e)
        {
            var page = new HistoryPage();
            ShowPage(page);
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            ClearRightContent();
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            // Regresar al inicio (limpia la pila hasta la raíz)
            await Shell.Current.Navigation.PopToRootAsync();
        }
    }
}
