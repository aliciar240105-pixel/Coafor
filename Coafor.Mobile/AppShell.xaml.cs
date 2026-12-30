using Coafor.Mobile.Views;

namespace Coafor.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(RegisterPage),
                typeof(RegisterPage));

            Routing.RegisterRoute(
                nameof(ClientsPage),
                typeof(ClientsPage));

            Routing.RegisterRoute(
                nameof(ServicesPage),
                typeof(ServicesPage));

            Routing.RegisterRoute(
                nameof(AppointmentsPage),
                typeof(AppointmentsPage));

            Routing.RegisterRoute(
                nameof(ReviewsPage),
                typeof(ReviewsPage));

            Routing.RegisterRoute(
                nameof(EmployeesPage),
                typeof(EmployeesPage));

            Routing.RegisterRoute(
                nameof(CategoriesPage),
                typeof(CategoriesPage));
        }
    }
}
