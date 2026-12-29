using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class ServicesPage : ContentPage
    {
        private const string Endpoint = "/api/services";

        public ServicesPage()
        {
            InitializeComponent();
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadServicesAsync();
        }

        private async Task LoadServicesAsync()
        {
            try
            {
                var services = await ApiService
                    .GetAllAsync<Service>(Endpoint);

                ServicesCollectionView.ItemsSource = services;
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca serviciile.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ServiceEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Service service)
            {
                await Navigation.PushAsync(
                    new ServiceEditPage(service));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Service service)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    $"Sigur dorești să ștergi serviciul {service.Name}?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{service.ID}");

                    await LoadServicesAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Serviciul nu a putut fi șters.",
                        "OK");
                }
            }
        }
    }
}
