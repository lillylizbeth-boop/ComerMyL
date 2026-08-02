using System;
using Microsoft.Maui.Controls;
using AppInterfaz.Models;
using AppInterfaz.Services;

namespace AppInterfaz.Views.Admin
{
    public partial class StaffManagementPage : ContentPage
    {
        public StaffManagementPage()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            StaffList.ItemsSource = null;
            StaffList.ItemsSource = UserService.GetByRole("Personal");
        }

        private void OnAddOrUpdate(object sender, EventArgs e)
        {
            var username = UsernameEntry.Text?.Trim();
            var password = PasswordEntry.Text?.Trim();
            var role = RolePicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                DisplayAlert("Error", "Complete Usuario, Contraseña y Rol.", "OK");
                return;
            }

            var existing = UserService.Users.FirstOrDefault(u => u.Username == username);
            var user = new AppUser { Username = username, Password = password, Role = role };
            if (existing is null)
                UserService.Add(user);
            else
                UserService.Update(user);

            UsernameEntry.Text = PasswordEntry.Text = string.Empty;
            RolePicker.SelectedIndex = -1;
            Refresh();
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string username)
            {
                UserService.Remove(username);
                Refresh();
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0 && e.CurrentSelection[0] is AppUser u)
            {
                UsernameEntry.Text = u.Username;
                PasswordEntry.Text = u.Password;
                RolePicker.SelectedItem = u.Role;
            }
        }
    }
}
