using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class ReviewsPage : ContentPage
    {
        private const string Endpoint = "/api/reviews";

        public ReviewsPage()
        {
            InitializeComponent();
        }

        private ApiService ApiService =>
            Handler!.MauiContext!.Services
                .GetRequiredService<ApiService>();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadReviewsAsync();
        }

        private async Task LoadReviewsAsync()
        {
            try
            {
                var reviews = await ApiService
                    .GetAllAsync<Review>(Endpoint);

                foreach (var review in reviews)
                {
                    review.CreatedAt =
                        review.CreatedAt.ToLocalTime();
                }

                ReviewsCollectionView.ItemsSource = reviews
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca recenziile.",
                    "OK");
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReviewEditPage());
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Review review)
            {
                await Navigation.PushAsync(
                    new ReviewEditPage(review));
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Review review)
            {
                bool confirm = await DisplayAlertAsync(
                    "Confirmare",
                    "Sigur dorești să ștergi această recenzie?",
                    "Da",
                    "Nu");

                if (!confirm)
                    return;

                try
                {
                    await ApiService.DeleteAsync(
                        $"{Endpoint}/{review.ID}");

                    await LoadReviewsAsync();
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Eroare",
                        "Recenzia nu a putut fi ștearsă.",
                        "OK");
                }
            }
        }
    }
}