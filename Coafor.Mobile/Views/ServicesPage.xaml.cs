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

            if (!await AuthService.IsLoggedInAsync())
            {
                await Shell.Current.GoToAsync("//LoginPage");
                return;
            }

            IsAdministrator = AuthService.IsAdministrator;

            OnPropertyChanged(nameof(IsAdministrator));

            AddServiceButton.IsVisible = IsAdministrator;

            await LoadServicesAsync();
        }

        private async Task LoadServicesAsync()
        {
            try
            {
                var services = await ApiService
                    .GetAllAsync<Service>(Endpoint);

                ServicesCollectionView.ItemsSource = services
                    .OrderBy(s => s.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async Task<bool> CanManageAsync()
        {
            if (!await AuthService.IsLoggedInAsync())
            {
                await Shell.Current.GoToAsync("//LoginPage");
                return false;
            }

            if (!AuthService.IsAdministrator)
            {
                await DisplayAlertAsync("Acces interzis",
                    "Doar administratorul poate modifica serviciile.",
                    "OK");
                return false;
            }

            return true;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!await CanManageAsync())
                return;

            await Navigation.PushAsync(new ServiceEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (!await CanManageAsync())
                return;

            if (sender is Button button &&
                button.CommandParameter is Service service)
            {
                await Navigation.PushAsync(
                    new ServiceEditPage(service));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!await CanManageAsync())
                return;

            if (sender is Button button &&
                button.CommandParameter is Service service)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi acest serviciu?",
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
                catch (Exception ex)
                {
                    await DisplayAlertAsync(
                        "Eroare", ex.Message, "OK");
                }
            }
        }
    }
}
