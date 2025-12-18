using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class DashboardPage : UserControl
    {
        private readonly VehicleRepository _vehicleRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly ClientRepository _clientRepository;
        private readonly PaymentRepository _paymentRepository;

        public DashboardPage()
        {
            InitializeComponent();

            _vehicleRepository = App.ServiceProvider.GetRequiredService<VehicleRepository>();
            _rentalRepository = App.ServiceProvider.GetRequiredService<RentalRepository>();
            _clientRepository = App.ServiceProvider.GetRequiredService<ClientRepository>();
            _paymentRepository = App.ServiceProvider.GetRequiredService<PaymentRepository>();

            LoadDashboardDataAsync();
        }

        private async void LoadDashboardDataAsync()
        {
            try
            {
                // Statistiques générales
                var vehicles = await _vehicleRepository.GetAllAsync();
                var totalVehicles = vehicles.Count();
                var availableVehicles = vehicles.Count(v => v.IsAvailable);

                TotalVehiclesText.Text = totalVehicles.ToString();
                AvailableVehiclesText.Text = availableVehicles.ToString();

                var activeRentals = await _rentalRepository.GetActiveRentalsAsync();
                ActiveRentalsText.Text = activeRentals.Count().ToString();

                var clients = await _clientRepository.GetAllAsync();
                TotalClientsText.Text = clients.Count().ToString();

                // Revenus du mois
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var allRentals = await _rentalRepository.GetAllAsync();
                var monthlyRevenue = allRentals
                    .Where(r => r.CreatedDate.Month == currentMonth &&
                               r.CreatedDate.Year == currentYear)
                    .Sum(r => r.TotalAmount);

                MonthlyRevenueText.Text = $"{monthlyRevenue:N2} MAD";

                // Locations récentes
                var recentRentals = allRentals
                    .OrderByDescending(r => r.CreatedDate)
                    .Take(5);

                RecentRentalsDataGrid.ItemsSource = recentRentals.ToList();

                // Véhicules disponibles
                var availableVehiclesList = vehicles.Where(v => v.IsAvailable).Take(5);
                AvailableVehiclesDataGrid.ItemsSource = availableVehiclesList.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données: {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}