using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class CategoriesPage : ContentPage
    {
        private const string Endpoint = "/api/categories";

        public CategoriesPage()
        {
            InitializeComponent();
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
                    .GetAllAsync<ServiceCategory>(Endpoint);

                CategoriesCollectionView.ItemsSource = categories
                    .OrderBy(c => c.Name)
                    .ToList();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca categoriile.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CategoryEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is ServiceCategory category)
            {
                await Navigation.PushAsync(
                    new CategoryEditPage(category));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is ServiceCategory category)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi această categorie?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{category.ID}");

                    await LoadCategoriesAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Categoria nu a putut fi ștearsă.",
                        "OK");
                }
            }
        }
    }
}
