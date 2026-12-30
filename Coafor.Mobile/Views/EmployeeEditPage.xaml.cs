using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace Coafor.Mobile.Views
{
    public partial class EmployeeEditPage : ContentPage
    {
        private readonly Employee _employee;
        private const string Endpoint = "/api/employees";

        public EmployeeEditPage() : this(new Employee())
        {
        }

        public EmployeeEditPage(Employee employee)
        {
            InitializeComponent();

            _employee = employee;

            TitleLabel.Text = employee.ID == 0
                ? "Adaugă angajat"
                : "Modifică angajat";

            FirstNameEntry.Text = employee.FirstName;
            LastNameEntry.Text = employee.LastName;
            SpecializationEntry.Text = employee.Specialization;
            PhoneEntry.Text = employee.Phone;
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string firstName = FirstNameEntry.Text?.Trim() ?? "";
            string lastName = LastNameEntry.Text?.Trim() ?? "";
            string specialization =
                SpecializationEntry.Text?.Trim() ?? "";
            string phone = PhoneEntry.Text?.Trim() ?? "";

            if (firstName.Length < 2 || firstName.Length > 50 ||
                lastName.Length < 2 || lastName.Length > 50)
            {
                await DisplayAlertAsync("Eroare",
                    "Numele și prenumele trebuie să aibă între 2 și 50 de caractere.",
                    "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(specialization))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu specializarea angajatului.",
                    "OK");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu un număr de telefon valid.",
                    "OK");
                return;
            }

            var employee = new Employee
            {
                ID = _employee.ID,
                FirstName = firstName,
                LastName = lastName,
                Specialization = specialization,
                Phone = phone
            };

            try
            {
                if (employee.ID == 0)
                {
                    await ApiService.AddAsync(
                        Endpoint, employee);
                }
                else
                {
                    await ApiService.UpdateAsync(
                        $"{Endpoint}/{employee.ID}", employee);
                }

                await DisplayAlertAsync("Succes",
                    "Angajatul a fost salvat.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Angajatul nu a putut fi salvat.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
