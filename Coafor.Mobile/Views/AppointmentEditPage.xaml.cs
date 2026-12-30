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

            NotesEditor.Text = appointment.Notes;

            var date = appointment.ID == 0
                ? DateTime.Now.AddHours(1)
                : appointment.AppointmentDate.ToLocalTime();

            AppointmentDatePicker.Date = date.Date;
            AppointmentTimePicker.Time = date.TimeOfDay;
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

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

                StatusPicker.ItemsSource = isAdmin
                    ? new List<string>
                    {
                        "Pending",
                        "Confirmed",
                        "Completed",
                        "Cancelled"
                    }
                    : new List<string>
                    {
                        _appointment.ID == 0
                            ? "Pending"
                            : _appointment.Status
                    };

                StatusPicker.SelectedItem = _appointment.ID == 0
                    ? "Pending"
                    : _appointment.Status;

                StatusPicker.IsEnabled = isAdmin;

                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async Task LoadDataAsync()
        {
            var clients = await ApiService
                .GetAllAsync<Client>("/api/clients");

            var employees = await ApiService
                .GetAllAsync<Employee>("/api/employees");

            var services = await ApiService
                .GetAllAsync<Service>("/api/services");

            bool isAdmin = AuthService.IsAdministrator;

            if (!isAdmin && clients.Count != 1)
            {
                throw new Exception(
                    "Profilul clientului nu a putut fi identificat.");
            }

            if (!isAdmin && _appointment.ID != 0 &&
                clients[0].ID != _appointment.ClientID)
            {
                throw new Exception(
                    "Nu ai acces la această programare.");
            }

            ClientPicker.ItemsSource = clients;

            ClientPicker.ItemDisplayBinding =
                new Binding(nameof(Client.FirstName));

            EmployeePicker.ItemsSource = employees;

            EmployeePicker.ItemDisplayBinding =
                new Binding(nameof(Employee.FirstName));

            ServicePicker.ItemsSource = services;

            ClientPicker.SelectedItem = isAdmin
                ? clients.FirstOrDefault(
                    c => c.ID == _appointment.ClientID)
                : clients[0];

            ClientPicker.IsEnabled = isAdmin;

            EmployeePicker.SelectedItem = employees
                .FirstOrDefault(
                    e => e.ID == _appointment.EmployeeID);

            ServicePicker.SelectedItem = services
                .FirstOrDefault(
                    s => s.ID == _appointment.ServiceID);
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                if (!await AuthService.IsLoggedInAsync())
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                    return;
                }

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
                        "Selectează data și ora.",
                        "OK");
                    return;
                }

                DateTime localDate = DateTime.SpecifyKind(
                    date.Date.Add(time),
                    DateTimeKind.Local);

                DateTime utcDate = localDate.ToUniversalTime();

                if ((_appointment.ID == 0 ||
                    utcDate != _appointment.AppointmentDate.ToUniversalTime())
                    && utcDate <= DateTime.UtcNow)
                {
                    await DisplayAlertAsync("Eroare",
                        "Programarea trebuie să fie în viitor.",
                        "OK");
                    return;
                }

                bool isAdmin = AuthService.IsAdministrator;

                string status = isAdmin
                    ? StatusPicker.SelectedItem?.ToString() ?? "Pending"
                    : _appointment.ID == 0
                        ? "Pending"
                        : _appointment.Status;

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
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare", ex.Message, "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
