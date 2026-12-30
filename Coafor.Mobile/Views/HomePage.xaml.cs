using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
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
                if (!await AuthService.IsLoggedInAsync())
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                    return;
                }

                bool isAdmin = AuthService.IsAdministrator;

                ClientsButton.IsVisible = true;

                ClientsButton.Text = isAdmin
                    ? "Clienți"
                    : "Profilul meu";

                EmployeesButton.IsVisible = isAdmin;
                CategoriesButton.IsVisible = isAdmin;
            }
            catch
            {
                AuthService.Logout();

                await Shell.Current.GoToAsync("//LoginPage");
            }
        }

        private async Task OpenPageAsync(
            string route, bool adminOnly = false)
        {
            if (!await AuthService.IsLoggedInAsync())
            {
                await Shell.Current.GoToAsync("//LoginPage");
                return;
            }

            if (adminOnly && !AuthService.IsAdministrator)
            {
                await DisplayAlertAsync("Acces interzis",
                    "Nu ai permisiunea necesară.",
                    "OK");
                return;
            }

            await Shell.Current.GoToAsync(route);
        }

        private async void OnClientsClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(ClientsPage));
        }

        private async void OnEmployeesClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(EmployeesPage), true);
        }

        private async void OnCategoriesClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(CategoriesPage), true);
        }

        private async void OnServicesClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(ServicesPage));
        }

        private async void OnAppointmentsClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(AppointmentsPage));
        }

        private async void OnReviewsClicked(
            object sender, EventArgs e)
        {
            await OpenPageAsync(nameof(ReviewsPage));
        }

        private async void OnLogoutClicked(
            object sender, EventArgs e)
        {
            bool confirm = await DisplayAlertAsync(
                "Deconectare",
                "Sigur dorești să te deconectezi?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            AuthService.Logout();

            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
