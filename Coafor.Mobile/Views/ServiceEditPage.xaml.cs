using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace Coafor.Mobile.Views
{
    public partial class ServiceEditPage : ContentPage
    {
        private readonly Service _service;
        private const string Endpoint = "/api/services";

        public ServiceEditPage() : this(new Service())
        {
        }

        public ServiceEditPage(Service service)
        {
            InitializeComponent();

            _service = service;

            TitleLabel.Text = service.ID == 0
                ? "Adaugă serviciu"
                : "Modifică serviciu";

            NameEntry.Text = service.Name;
            DescriptionEditor.Text = service.Description;

            if (service.ID != 0)
            {
                PriceEntry.Text = service.Price.ToString("F2");
                DurationEntry.Text = service.DurationMinutes.ToString();
            }
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await ApiService
                    .GetAllAsync<ServiceCategory>("/api/categories");

                CategoryPicker.ItemsSource = categories;

                CategoryPicker.SelectedItem = categories
                    .FirstOrDefault(c =>
                        c.ID == _service.ServiceCategoryID);
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca categoriile.",
                    "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text?.Trim() ?? "";
            string description = DescriptionEditor.Text?.Trim() ?? "";

            if (name.Length < 2 || name.Length > 50)
            {
                await DisplayAlertAsync("Eroare",
                    "Numele trebuie să aibă între 2 și 50 de caractere.",
                    "OK");
                return;
            }

            string priceText = (PriceEntry.Text ?? "")
                .Trim().Replace(',', '.');

            if (!decimal.TryParse(priceText,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal price) || price <= 0)
            {
                await DisplayAlertAsync("Eroare",
                    "Introdu un preț valid, mai mare decât zero.",
                    "OK");
                return;
            }

            if (!int.TryParse(DurationEntry.Text, out int duration) ||
                duration < 5 || duration > 480)
            {
                await DisplayAlertAsync("Eroare",
                    "Durata trebuie să fie între 5 și 480 de minute.",
                    "OK");
                return;
            }

            if (CategoryPicker.SelectedItem is not ServiceCategory category)
            {
                await DisplayAlertAsync("Eroare",
                    "Selectează o categorie.",
                    "OK");
                return;
            }

            var service = new Service
            {
                ID = _service.ID,
                Name = name,
                Description = description,
                Price = price,
                DurationMinutes = duration,
                ServiceCategoryID = category.ID
            };

            try
            {
                if (service.ID == 0)
                {
                    await ApiService.AddAsync(Endpoint, service);
                }
                else
                {
                    await ApiService.UpdateAsync(
                        $"{Endpoint}/{service.ID}", service);
                }

                await DisplayAlertAsync("Succes",
                    "Serviciul a fost salvat.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Serviciul nu a putut fi salvat.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
