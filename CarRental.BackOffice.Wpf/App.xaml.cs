using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Context;
using CarRental.Data.Repositories;
using CarRental.Data.Services;
using CarRental.Domain.Interfaces;

namespace CarRental.BackOffice.Wpf
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Configuration de la base de données
            services.AddDbContext<CarRentalDbContext>(options =>
                options.UseSqlite("Data Source=carrentaldb.db"));

            // Repositories
            services.AddScoped<VehicleRepository>();
            services.AddScoped<RentalRepository>();
            services.AddScoped<ClientRepository>();
            services.AddScoped<UserRepository>();
            services.AddScoped<PaymentRepository>();
            services.AddScoped<MaintenanceAlertRepository>();
            services.AddScoped<VehicleTypeRepository>();

            // Services
            services.AddScoped<IEmailService>(sp =>
                new EmailService(
                    "smtp.gmail.com",
                    587,
                    "votre-email@gmail.com",
                    "votre-mot-de-passe-app"
                ));
            services.AddScoped<IQRCodeService, QRCodeService>();
            services.AddScoped<IPdfService, PdfService>();
            services.AddScoped<IExportService, ExportService>();

            // Windows
            services.AddTransient<Views.LoginWindow>();
            services.AddTransient<Views.MainWindow>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Initialiser la base de données
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<CarRentalDbContext>();
                    await DatabaseInitializer.InitializeAsync(context);
                }

                // Afficher la fenêtre de connexion
                var loginWindow = _serviceProvider.GetRequiredService<Views.LoginWindow>();
                loginWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'initialisation: {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }

        public static ServiceProvider ServiceProvider =>
            ((App)Current)._serviceProvider;
    }
}
