using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Mail;

namespace Coafor.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private AuthService AuthService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<AuthService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                if (await AuthService.IsLoggedInAsync())
                {
                    await Shell.Current.GoToAsync("//HomePage");
                }
            }
            catch
            {
                AuthService.Logout();
            }
        }

        private async void OnLoginClicked(
            object sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Eroare",
                    "Completează toate câmpurile.",
                    "OK");
                return;
            }

            if (!MailAddress.TryCreate(email, out _))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu o adresă de email validă.",
                    "OK");
                return;
            }

            try
            {
                await AuthService.LoginAsync(email, password);

                PasswordEntry.Text = "";

                await Shell.Current.GoToAsync("//HomePage");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async void OnRegisterClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(RegisterPage));
        }
    }
}