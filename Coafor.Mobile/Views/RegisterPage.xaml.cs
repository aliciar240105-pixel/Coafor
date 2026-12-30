using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Coafor.Mobile.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private AuthService AuthService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<AuthService>();

        private async void OnRegisterClicked(
            object sender, EventArgs e)
        {
            string firstName =
                FirstNameEntry.Text?.Trim() ?? "";

            string lastName =
                LastNameEntry.Text?.Trim() ?? "";

            string phone =
                PhoneEntry.Text?.Trim() ?? "";

            string email =
                EmailEntry.Text?.Trim() ?? "";

            string password =
                PasswordEntry.Text ?? "";

            string confirmPassword =
                ConfirmPasswordEntry.Text ?? "";

            if (firstName.Length < 2 ||
                firstName.Length > 50 ||
                lastName.Length < 2 ||
                lastName.Length > 50)
            {
                await DisplayAlertAsync("Eroare",
                    "Numele și prenumele trebuie să aibă între 2 și 50 de caractere.",
                    "OK");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu un număr de telefon valid.",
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

            if (password.Length < 6)
            {
                await DisplayAlertAsync("Eroare",
                    "Parola trebuie să aibă minimum 6 caractere.",
                    "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlertAsync("Eroare",
                    "Parolele nu coincid.",
                    "OK");
                return;
            }

            try
            {
                await AuthService.RegisterAsync(
                    firstName,
                    lastName,
                    phone,
                    email,
                    password);

                await DisplayAlertAsync("Succes",
                    "Contul a fost creat. Te poți autentifica.",
                    "OK");

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async void OnBackClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
