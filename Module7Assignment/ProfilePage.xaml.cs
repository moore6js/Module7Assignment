using System;
using Microsoft.Maui.Controls;

namespace Module7Assignment
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Email), "email")]
    public partial class ProfilePage : ContentPage
    {
        string username = string.Empty;
        string email = string.Empty;

        public ProfilePage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        public string Username
        {
            get => username;
            set
            {
                if (username == value) return;
                username = Uri.UnescapeDataString(value ?? string.Empty);
                OnPropertyChanged(nameof(Username));
            }
        }

        public string Email
        {
            get => email;
            set
            {
                if (email == value) return;
                email = Uri.UnescapeDataString(value ?? string.Empty);
                OnPropertyChanged(nameof(Email));
            }
        }

        async void OnSignOutClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//signup");
        }
    }
}