namespace MauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("productdetail", typeof(Views.ProductDetailPage));
            Routing.RegisterRoute("login", typeof(Views.LoginPage));
            Routing.RegisterRoute("register", typeof(Views.RegisterPage));
            Routing.RegisterRoute("profile", typeof(Views.ProfilePage));
            Routing.RegisterRoute("admin", typeof(Views.AdminProductsPage));
            Routing.RegisterRoute("admin/edit", typeof(Views.AdminProductEditPage));
        }
    }
}