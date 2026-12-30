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
            BindingContext = this;
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        private AuthService AuthService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<AuthService>();

        public bool IsAdministrator { get; private set; }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!await CheckSessionAsync())
                return;

            IsAdministrator = AuthService.IsAdministrator;

            OnPropertyChanged(nameof(IsAdministrator));

            AddClientButton.IsVisible = IsAdministrator;

            TitleLabel.Text = IsAdministrator
                ? "Clienți"
                : "Profilul meu";

            await LoadClientsAsync();
        }

        private async Task<bool> CheckSessionAsync()
        {
            if (!await AuthService.IsLoggedInAsync())
            {
                await Shell.Current.GoToAsync("//LoginPage");
                return false;
            }

            return true;
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                ClientsCollectionView.ItemsSource = null;

                var clients = await ApiService
                    .GetAllAsync<Client>(Endpoint);

                if (!IsAdministrator && clients.Count > 1)
                {
                    await DisplayAlertAsync("Eroare",
                        "Serverul nu a restricționat corect accesul la profil.",
                        "OK");
                    return;
                }

                ClientsCollectionView.ItemsSource = clients
                    .OrderBy(c => c.LastName)
                    .ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!await CheckSessionAsync())
                return;

            if (!AuthService.IsAdministrator)
                return;

            await Navigation.PushAsync(new ClientEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (!await CheckSessionAsync())
                return;

            if (sender is Button button &&
                button.CommandParameter is Client client)
            {
                await Navigation.PushAsync(
                    new ClientEditPage(client));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!await CheckSessionAsync())
                return;

            if (!AuthService.IsAdministrator)
                return;

            if (sender is Button button &&
                button.CommandParameter is Client client)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi acest client?",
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
                catch (Exception ex)
                {
                    await DisplayAlertAsync(
                        "Eroare", ex.Message, "OK");
                }
            }
        }
    }
}
