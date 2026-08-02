using Microsoft.Maui.Controls;

namespace AppInterfaz.Views
{
    public partial class AccountPage : ContentPage
    {
        private readonly string _username;
        private readonly string _role;

        public AccountPage(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            UsernameLabel.Text = $"Usuario: {username}";
            RoleLabel.Text = $"Rol: {role}";

            AdminPanelButton.IsVisible = _role == "Administrador";
        }

        private async void OnAdminPanelClicked(object sender, EventArgs e)
        {
            // Abrir panel de administración
            await Shell.Current.Navigation.PushAsync(new Admin.AdminDashboardPage());
        }
    }
}
