using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Coafor.Mobile.Views
{
    public partial class ClientEditPage : ContentPage
    {
        private readonly Client _client;
        private const string Endpoint = "/api/clients";

        public ClientEditPage() : this(new Client())
        {
        }

        public ClientEditPage(Client client)
        {
            InitializeComponent();

            _client = client;

            TitleLabel.Text = client.ID == 0
                ? "Adaugă client"
                : "Modifică client";

            FirstNameEntry.Text = client.FirstName;
            LastNameEntry.Text = client.LastName;
            PhoneEntry.Text = client.Phone;
            EmailEntry.Text = client.Email;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string firstName = FirstNameEntry.Text?.Trim() ?? "";
            string lastName = LastNameEntry.Text?.Trim() ?? "";
            string phone = PhoneEntry.Text?.Trim() ?? "";
            string email = EmailEntry.Text?.Trim() ?? "";

            if (firstName.Length < 2 || firstName.Length > 50 ||
                lastName.Length < 2 || lastName.Length > 50)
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

            var client = new Client
            {
                ID = _client.ID,
                UserId = _client.UserId,
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                Email = email
            };

            try
            {
                var apiService = Handler!.MauiContext!
                    .Services.GetRequiredService<ApiService>();

                if (client.ID == 0)
                {
                    await apiService.AddAsync(Endpoint, client);
                }
                else
                {
                    await apiService.UpdateAsync(
                        $"{Endpoint}/{client.ID}", client);
                }

                await DisplayAlertAsync("Succes",
                    "Datele au fost salvate.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Datele clientului nu au putut fi salvate.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
