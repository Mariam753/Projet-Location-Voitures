using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.Domain.Entities;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class VehiclesPage : UserControl
    {
        private readonly VehicleRepository _vehicleRepository;

        public VehiclesPage()
        {
            InitializeComponent();
            _vehicleRepository = App.ServiceProvider.GetRequiredService<VehicleRepository>();
            LoadVehiclesAsync();
        }

        private async void LoadVehiclesAsync()
        {
            try
            {
                var vehicles = await _vehicleRepository.GetAllAsync();
                VehiclesDataGrid.ItemsSource = vehicles.ToList();
                VehicleCountText.Text = $"{vehicles.Count()} véhicule(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadVehiclesAsync();
                return;
            }

            var allVehicles = VehiclesDataGrid.ItemsSource as System.Collections.Generic.List<Vehicle>;
            if (allVehicles != null)
            {
                var filtered = allVehicles.Where(v =>
                    v.Brand.ToLower().Contains(searchText) ||
                    v.Model.ToLower().Contains(searchText) ||
                    v.RegistrationNumber.ToLower().Contains(searchText) ||
                    v.Color.ToLower().Contains(searchText)
                ).ToList();

                VehiclesDataGrid.ItemsSource = filtered;
                VehicleCountText.Text = $"{filtered.Count} véhicule(s)";
            }
        }

        private void AddVehicleButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fonctionnalité d'ajout de véhicule à implémenter", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            // TODO: Ouvrir une fenêtre de dialogue pour ajouter un véhicule
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadVehiclesAsync();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vehicle = button?.Tag as Vehicle;

            if (vehicle != null)
            {
                MessageBox.Show($"Édition du véhicule: {vehicle.Brand} {vehicle.Model}", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                // TODO: Ouvrir une fenêtre de dialogue pour éditer
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vehicle = button?.Tag as Vehicle;

            if (vehicle != null)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer le véhicule {vehicle.Brand} {vehicle.Model}?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _vehicleRepository.DeleteAsync(vehicle.VehicleId);
                        MessageBox.Show("Véhicule supprimé avec succès", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadVehiclesAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vehicle = button?.Tag as Vehicle;

            if (vehicle != null)
            {
                var details = $"Détails du véhicule:\n\n" +
                             $"ID: {vehicle.VehicleId}\n" +
                             $"Marque: {vehicle.Brand}\n" +
                             $"Modèle: {vehicle.Model}\n" +
                             $"Année: {vehicle.Year}\n" +
                             $"Immatriculation: {vehicle.RegistrationNumber}\n" +
                             $"Couleur: {vehicle.Color}\n" +
                             $"Places: {vehicle.Seats}\n" +
                             $"Tarif journalier: {vehicle.DailyRate:N2} MAD\n" +
                             $"Kilométrage: {vehicle.Mileage:N0} km\n" +
                             $"Disponible: {(vehicle.IsAvailable ? "Oui" : "Non")}";

                MessageBox.Show(details, "Détails du véhicule", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void VehiclesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Optionnel: faire quelque chose quand la sélection change
        }
    }
}