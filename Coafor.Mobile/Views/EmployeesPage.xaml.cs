using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class EmployeesPage : ContentPage
    {
        private const string Endpoint = "/api/employees";

        public EmployeesPage()
        {
            InitializeComponent();
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var employees = await ApiService
                    .GetAllAsync<Employee>(Endpoint);

                EmployeesCollectionView.ItemsSource = employees
                    .OrderBy(e => e.LastName)
                    .ThenBy(e => e.FirstName)
                    .ToList();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca angajații.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmployeeEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Employee employee)
            {
                await Navigation.PushAsync(
                    new EmployeeEditPage(employee));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Employee employee)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi acest angajat?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{employee.ID}");

                    await LoadEmployeesAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Angajatul nu a putut fi șters.",
                        "OK");
                }
            }
        }
    }
}
