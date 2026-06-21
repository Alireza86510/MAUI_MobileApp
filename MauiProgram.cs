using Microsoft.Extensions.Logging;

namespace MauiApp
{
    public static class MauiProgram
    {
        public static global::Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
        {
            var builder = global::Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>();

            builder.ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

            var services = builder.Services;
            services.AddSingleton<Services.IProductService, Services.ProductService>();
            services.AddSingleton<Services.ICartService, Services.CartService>();
            services.AddSingleton<Services.IAuthService, Services.AuthService>();
            // ViewModels
            services.AddTransient<ViewModels.LoginViewModel>();
            services.AddTransient<ViewModels.RegisterViewModel>();
            services.AddTransient<ViewModels.ProductsViewModel>();
            services.AddTransient<ViewModels.ProductDetailViewModel>();
            services.AddTransient<ViewModels.CartViewModel>();
            services.AddTransient<ViewModels.ProfileViewModel>();
            services.AddTransient<ViewModels.AdminProductsViewModel>();
            services.AddTransient<ViewModels.AdminProductViewModel>();
            // Views
            services.AddTransient<Views.LoginPage>();
            services.AddTransient<Views.RegisterPage>();
            services.AddTransient<Views.ProductsPage>();
            services.AddTransient<Views.ProductDetailPage>();
            services.AddTransient<Views.CartPage>();
            services.AddTransient<Views.ProfilePage>();
            services.AddTransient<Views.AdminProductsPage>();
            services.AddTransient<Views.AdminProductEditPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            ServiceProviderHolder.ServiceProvider = app.Services;
            return app;
        }
    }
}
