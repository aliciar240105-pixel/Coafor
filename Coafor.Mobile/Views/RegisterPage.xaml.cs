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

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            string firstName = FirstNameEntry.Text?.Trim() ?? "";
            string lastName = LastNameEntry.Text?.Trim() ?? "";
            string phone = PhoneEntry.Text?.Trim() ?? "";
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";
            string confirmPassword = ConfirmPasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                await DisplayAlertAsync("Eroare",
                    "Completează toate câmpurile.", "OK");
                return;
            }

            if (firstName.Length < 2 || firstName.Length > 50 ||
                lastName.Length < 2 || lastName.Length > 50)
            {
                await DisplayAlertAsync("Eroare",
                    "Numele și prenumele trebuie să aibă între 2 și 50 de caractere.", "OK");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu un număr de telefon valid.", "OK");
                return;
            }

            if (!MailAddress.TryCreate(email, out _))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu o adresă de email validă.", "OK");
                return;
            }

            if (password.Length < 6)
            {
                await DisplayAlertAsync("Eroare",
                    "Parola trebuie să conțină minimum 6 caractere.", "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlertAsync("Eroare",
                    "Parolele nu coincid.", "OK");
                return;
            }

            await DisplayAlertAsync("Informare",
                "Înregistrarea necesită conectarea la server.", "OK");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
