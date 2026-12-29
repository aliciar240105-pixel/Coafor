using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class ClientsPage : ContentPage
    {
        private const string Endpoint = "/api/clients";

        public ClientsPage()
        {
            InitializeComponent();
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClientsAsync();
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                var clients = await ApiService
                    .GetAllAsync<Client>(Endpoint);

                ClientsCollectionView.ItemsSource = clients;
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca datele clienților.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClientEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Client client)
            {
                await Navigation.PushAsync(
                    new ClientEditPage(client));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Client client)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    $"Sigur dorești să ștergi clientul {client.FirstName} {client.LastName}?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{client.ID}");

                    await LoadClientsAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Clientul nu a putut fi șters.",
                        "OK");
                }
            }
        }
    }
}
