using System;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class MaintenanceAlertDialog : Window
    {
        private readonly VehicleRepository _vehicleRepository;
        public MaintenanceAlert Alert { get; private set; }

        public MaintenanceAlertDialog(string v)
        {
            InitializeComponent();
            _vehicleRepository = App.ServiceProvider.GetRequiredService<VehicleRepository>();

            // ✅ CORRECTION : Initialiser ResolutionNotes
            Alert = new MaintenanceAlert
            {
                AlertDate = DateTime.Now,
                ResolutionNotes = string.Empty  // ← AJOUTEZ CETTE LIGNE
            };

            LoadVehicles();
            LoadMaintenanceTypes();
        }

        private async void LoadVehicles()
        {
            try
            {
                var vehicles = await _vehicleRepository.GetAllAsync();
                VehicleComboBox.ItemsSource = vehicles.ToList();
                VehicleComboBox.DisplayMemberPath = "FullName";
                VehicleComboBox.SelectedValuePath = "VehicleId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadMaintenanceTypes()
        {
            TypeComboBox.ItemsSource = Enum.GetValues(typeof(MaintenanceType));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (VehicleComboBox.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un type d'entretien", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("La description est requise", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Alert.VehicleId = (int)VehicleComboBox.SelectedValue;
            Alert.Type = (MaintenanceType)TypeComboBox.SelectedValue;
            Alert.Description = DescriptionTextBox.Text.Trim();
            Alert.IsResolved = false;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}