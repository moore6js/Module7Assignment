using System;
using Microsoft.Maui.Controls;

namespace Module7Assignment
{
    public partial class SignupPage : ContentPage
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        async void OnSignUpClicked(object? sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;
            var username = UsernameEntry.Text;
            var email = EmailEntry.Text;
            var password = PasswordEntry.Text;
            var confirm = ConfirmPasswordEntry.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                ErrorLabel.Text = "All fields are required.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (password != confirm)
            {
                ErrorLabel.Text = "Passwords do not match.";
                ErrorLabel.IsVisible = true;
                return;
            }

            var u = Uri.EscapeDataString(username);
            var em = Uri.EscapeDataString(email);

            await Shell.Current.GoToAsync($"//profile?username={u}&email={em}");
        }
    }
}