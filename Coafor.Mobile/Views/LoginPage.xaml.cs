using System.Net.Mail;

namespace Coafor.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Eroare",
                    "Completează toate câmpurile.", "OK");
                return;
            }

            if (!MailAddress.TryCreate(email, out _))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu o adresă de email validă.", "OK");
                return;
            }

            await DisplayAlertAsync("Informare",
                "Autentificarea necesită conectarea la server.",
                "OK");
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }
}
