using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using CarRental.Data.Repositories;
using CarRental.Data.Services;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class ExportPage : UserControl
    {
        private readonly IExportService _exportService;
        private readonly VehicleRepository _vehicleRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly ClientRepository _clientRepository;

        public ExportPage()
        {
            InitializeComponent();
            _exportService = App.ServiceProvider.GetRequiredService<IExportService>();
            _vehicleRepository = App.ServiceProvider.GetRequiredService<VehicleRepository>();
            _rentalRepository = App.ServiceProvider.GetRequiredService<RentalRepository>();
            _clientRepository = App.ServiceProvider.GetRequiredService<ClientRepository>();
        }

        private async void ExportVehiclesExcelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var vehicles = await _vehicleRepository.GetAllAsync();
                var bytes = await _exportService.ExportToExcelAsync(vehicles, "Véhicules");

                var saveDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Vehicules_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.WriteAllBytes(saveDialog.FileName, bytes);
                    MessageBox.Show("Export réussi!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExportRentalsExcelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var rentals = await _rentalRepository.GetAllAsync();
                var bytes = await _exportService.ExportToExcelAsync(rentals, "Locations");

                var saveDialog = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Locations_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.WriteAllBytes(saveDialog.FileName, bytes);
                    MessageBox.Show("Export réussi!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExportClientsCsvButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var clients = await _clientRepository.GetAllAsync();
                var csv = await _exportService.ExportToCsvAsync(clients);

                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv",
                    FileName = $"Clients_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.WriteAllText(saveDialog.FileName, csv);
                    MessageBox.Show("Export réussi!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
