using Coafor.Mobile.Models;
using Coafor.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Coafor.Mobile.Views
{
    public partial class ReviewEditPage : ContentPage
    {
        private readonly Review _review;
        private const string Endpoint = "/api/reviews";

        public ReviewEditPage() : this(new Review())
        {
        }

        public ReviewEditPage(Review review)
        {
            InitializeComponent();

            _review = review;

            TitleLabel.Text = review.ID == 0
                ? "Adaugă recenzie"
                : "Modifică recenzie";

            RatingPicker.ItemsSource = new List<int>
            {
                1, 2, 3, 4, 5
            };

            if (review.ID != 0)
            {
                RatingPicker.SelectedItem = review.Rating;
            }

            CommentEditor.Text = review.Comment;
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
                    .GetAllAsync<Appointment>("/api/appointments");

                var reviews = await ApiService
                    .GetAllAsync<Review>(Endpoint);

                var availableAppointments = appointments
                    .Where(a => a.Status == "Completed" &&
                        !reviews.Any(r =>
                            r.AppointmentID == a.ID &&
                            r.ID != _review.ID))
                    .ToList();

                AppointmentPicker.ItemsSource =
                    availableAppointments;

                AppointmentPicker.ItemDisplayBinding =
                    new Binding(nameof(Appointment.AppointmentDate),
                        stringFormat: "{0:dd.MM.yyyy HH:mm}");

                AppointmentPicker.SelectedItem =
                    availableAppointments.FirstOrDefault(
                        a => a.ID == _review.AppointmentID);

                if (_review.ID != 0)
                {
                    AppointmentPicker.IsEnabled = false;
                }

                if (availableAppointments.Count == 0)
                {
                    await DisplayAlertAsync("Informare",
                        "Nu există programări disponibile pentru recenzie.",
                        "OK");
                }
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu s-au putut încărca programările.",
                    "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (AppointmentPicker.SelectedItem
                is not Appointment appointment)
            {
                await DisplayAlertAsync("Eroare",
                    "Selectează o programare finalizată.",
                    "OK");
                return;
            }

            if (RatingPicker.SelectedItem is not int rating ||
                rating < 1 || rating > 5)
            {
                await DisplayAlertAsync("Eroare",
                    "Evaluarea trebuie să fie între 1 și 5.",
                    "OK");
                return;
            }

            string comment = CommentEditor.Text?.Trim() ?? "";

            if (comment.Length > 500)
            {
                await DisplayAlertAsync("Eroare",
                    "Comentariul poate avea maximum 500 de caractere.",
                    "OK");
                return;
            }

            var review = new Review
            {
                ID = _review.ID,
                AppointmentID = appointment.ID,
                Rating = rating,
                Comment = comment,
                CreatedAt = _review.ID == 0
                    ? DateTime.UtcNow
                    : _review.CreatedAt.ToUniversalTime()
            };

            try
            {
                if (review.ID == 0)
                {
                    await ApiService.AddAsync(
                        Endpoint, review);
                }
                else
                {
                    await ApiService.UpdateAsync(
                        $"{Endpoint}/{review.ID}", review);
                }

                await DisplayAlertAsync("Succes",
                    "Recenzia a fost salvată.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Eroare",
                    "Recenzia nu a putut fi salvată.",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
