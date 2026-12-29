using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class AppointmentEditPage : ContentPage
    {
        private readonly Appointment _appointment;
        private const string Endpoint = "/api/appointments";

        public AppointmentEditPage() : this(new Appointment())
        {
        }

        public AppointmentEditPage(Appointment appointment)
        {
            InitializeComponent();

            _appointment = appointment;

            TitleLabel.Text = appointment.ID == 0
                ? "Adaugă programare"
                : "Modifică programare";

            StatusPicker.ItemsSource = new List<string>
            {
                "Pending",
                "Confirmed",
                "Completed",
                "Cancelled"
            };

            StatusPicker.SelectedItem = appointment.ID == 0
                ? "Pending"
                : appointment.Status;

            NotesEditor.Text = appointment.Notes;

            if (appointment.ID == 0)
            {
                AppointmentDatePicker.Date = DateTime.Today;
                AppointmentTimePicker.Time = new TimeSpan(10, 0, 0);
            }
            else
            {
                var localDate = appointment.AppointmentDate.ToLocalTime();

                AppointmentDatePicker.Date = localDate.Date;
                AppointmentTimePicker.Time = localDate.TimeOfDay;
            }
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var clients = await ApiService
                    .GetAllAsync<Client>("/api/clients");

                var employees = await ApiService
                    .GetAllAsync<Employee>("/api/employees");

                var services = await ApiService
                    .GetAllAsync<Service>("/api/services");

                ClientPicker.ItemsSource = clients;
                ClientPicker.ItemDisplayBinding =
                    new Binding(nameof(Client.FirstName));

                EmployeePicker.ItemsSource = employees;
                EmployeePicker.ItemDisplayBinding =
                    new Binding(nameof(Employee.FirstName));

                ServicePicker.ItemsSource = services;

                ClientPicker.SelectedItem = clients
                    .FirstOrDefault(c => c.ID == _appointment.ClientID);

                EmployeePicker.SelectedItem = employees
                    .FirstOrDefault(e => e.ID == _appointment.EmployeeID);

                ServicePicker.SelectedItem = services
                    .FirstOrDefault(s => s.ID == _appointment.ServiceID);
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca datele necesare programării.",
                    "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (ClientPicker.SelectedItem is not Client client ||
                EmployeePicker.SelectedItem is not Employee employee ||
                ServicePicker.SelectedItem is not Service service)
            {
                await DisplayAlertAsync("Eroare",
                    "Selectează clientul, angajatul și serviciul.",
                    "OK");
                return;
            }

            if (AppointmentDatePicker.Date is not DateTime date ||
                AppointmentTimePicker.Time is not TimeSpan time)
            {
                await DisplayAlertAsync("Eroare",
                    "Selectează data și ora programării.",
                    "OK");
                return;
            }

            DateTime appointmentDate = date.Date.Add(time);

            appointmentDate = DateTime.SpecifyKind(
                appointmentDate, DateTimeKind.Local);

            DateTime utcDate = appointmentDate.ToUniversalTime();

            if ((_appointment.ID == 0 ||
                 utcDate != _appointment.AppointmentDate.ToUniversalTime()) &&
                utcDate <= DateTime.UtcNow)
            {
                await DisplayAlertAsync("Eroare",
                    "Programarea trebuie să fie în viitor.",
                    "OK");
                return;
            }

            if (StatusPicker.SelectedItem is not string status)
            {
                await DisplayAlertAsync("Eroare",
                    "Selectează statusul programării.",
                    "OK");
                return;
            }

            var appointment = new Appointment
            {
                ID = _appointment.ID,
                ClientID = client.ID,
                EmployeeID = employee.ID,
                ServiceID = service.ID,
                AppointmentDate = utcDate,
                Status = status,
                Notes = NotesEditor.Text?.Trim() ?? ""
            };

            try
            {
                if (appointment.ID == 0)
                {
                    await ApiService.AddAsync(
                        Endpoint, appointment);
                }
                else
                {
                    await ApiService.UpdateAsync(
                        $"{Endpoint}/{appointment.ID}",
                        appointment);
                }

                await DisplayAlertAsync("Succes",
                    "Programarea a fost salvată.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Programarea nu a putut fi salvată.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
