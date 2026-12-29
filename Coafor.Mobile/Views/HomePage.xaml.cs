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

        private async void OnClientsClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("ClientsPage");
        }

        private async void OnEmployeesClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("EmployeesPage");
        }

        private async void OnCategoriesClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("CategoriesPage");
        }

        private async void OnServicesClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("ServicesPage");
        }

        private async void OnAppointmentsClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("AppointmentsPage");
        }

        private async void OnReviewsClicked(object sender, EventArgs e)
        {
            await OpenPageAsync("ReviewsPage");
        }

        private async Task OpenPageAsync(string route)
        {
            try
            {
                await Shell.Current.GoToAsync(route);
            }
            catch (ArgumentException)
            {
                await DisplayAlertAsync("Informare",
                    "Această secțiune este în curs de implementare.",
                    "OK");
            }
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlertAsync(
                "Deconectare",
                "Sigur dorești să te deconectezi?",
                "Da",
                "Nu");

            if (confirm)
            {
                var authService = Handler!.MauiContext!
                    .Services.GetRequiredService<AuthService>();

                authService.Logout();

                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}
