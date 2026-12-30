using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class CategoryEditPage : ContentPage
    {
        private readonly ServiceCategory _category;
        private const string Endpoint = "/api/categories";

        public CategoryEditPage() : this(new ServiceCategory())
        {
        }

        public CategoryEditPage(ServiceCategory category)
        {
            InitializeComponent();

            _category = category;

            TitleLabel.Text = category.ID == 0
                ? "Adaugă categorie"
                : "Modifică categorie";

            NameEntry.Text = category.Name;
            DescriptionEditor.Text = category.Description;
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text?.Trim() ?? "";
            string description =
                DescriptionEditor.Text?.Trim() ?? "";

            if (name.Length < 2 || name.Length > 50)
            {
                await DisplayAlertAsync("Eroare",
                    "Denumirea trebuie să aibă între 2 și 50 de caractere.",
                    "OK");
                return;
            }

            var category = new ServiceCategory
            {
                ID = _category.ID,
                Name = name,
                Description = description
            };

            try
            {
                if (category.ID == 0)
                {
                    await ApiService.AddAsync(
                        Endpoint, category);
                }
                else
                {
                    await ApiService.UpdateAsync(
                        $"{Endpoint}/{category.ID}", category);
                }

                await DisplayAlertAsync("Succes",
                    "Categoria a fost salvată.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Categoria nu a putut fi salvată.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
