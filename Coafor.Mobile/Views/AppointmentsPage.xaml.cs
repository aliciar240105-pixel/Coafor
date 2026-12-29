using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class AppointmentsPage : ContentPage
    {
        private const string Endpoint = "/api/appointments";

        public AppointmentsPage()
        {
            InitializeComponent();
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAppointmentsAsync();
        }

        private async Task LoadAppointmentsAsync()
        {
            try
            {
                var appointments = await ApiService
                    .GetAllAsync<Appointment>(Endpoint);

                foreach (var appointment in appointments)
                {
                    appointment.AppointmentDate =
                        appointment.AppointmentDate.ToLocalTime();
                }

                AppointmentsCollectionView.ItemsSource = appointments
                    .OrderBy(a => a.AppointmentDate)
                    .ToList();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca programările.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AppointmentEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Appointment appointment)
            {
                await Navigation.PushAsync(
                    new AppointmentEditPage(appointment));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Appointment appointment)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi această programare?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{appointment.ID}");

                    await LoadAppointmentsAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Programarea nu a putut fi ștearsă.",
                        "OK");
                }
            }
        }
    }
}
