using System;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.Domain.Entities;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class VehicleDialog : Window
    {
        private readonly VehicleTypeRepository _vehicleTypeRepository;
        public Vehicle Vehicle { get; private set; }
        private bool isEditMode = false;

        public VehicleDialog(Vehicle vehicle = null)
        {
            InitializeComponent();
            _vehicleTypeRepository = App.ServiceProvider.GetRequiredService<VehicleTypeRepository>();

            if (vehicle != null)
            {
                isEditMode = true;
                Vehicle = vehicle;
                Title = "Modifier un véhicule";
            }
            else
            {
                Vehicle = new Vehicle { CreatedDate = DateTime.Now, IsAvailable = true };
                Title = "Nouveau véhicule";
            }

            LoadVehicleTypes();
            if (isEditMode) LoadVehicleData();
        }

        private async void LoadVehicleTypes()
        {
            try
            {
                var types = await _vehicleTypeRepository.GetAllAsync();
                VehicleTypeComboBox.ItemsSource = types.ToList();
                VehicleTypeComboBox.DisplayMemberPath = "Name";
                VehicleTypeComboBox.SelectedValuePath = "VehicleTypeId";

                if (isEditMode)
                    VehicleTypeComboBox.SelectedValue = Vehicle.VehicleTypeId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadVehicleData()
        {
            BrandTextBox.Text = Vehicle.Brand;
            ModelTextBox.Text = Vehicle.Model;
            YearTextBox.Text = Vehicle.Year.ToString();
            RegistrationTextBox.Text = Vehicle.RegistrationNumber;
            ColorTextBox.Text = Vehicle.Color;
            SeatsTextBox.Text = Vehicle.Seats.ToString();
            DailyRateTextBox.Text = Vehicle.DailyRate.ToString("N2");
            MileageTextBox.Text = Vehicle.Mileage.ToString();
            IsAvailableCheckBox.IsChecked = Vehicle.IsAvailable;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            Vehicle.Brand = BrandTextBox.Text.Trim();
            Vehicle.Model = ModelTextBox.Text.Trim();
            Vehicle.Year = int.Parse(YearTextBox.Text);
            Vehicle.RegistrationNumber = RegistrationTextBox.Text.Trim();
            Vehicle.VehicleTypeId = (int)VehicleTypeComboBox.SelectedValue;
            Vehicle.Color = ColorTextBox.Text.Trim();
            Vehicle.Seats = int.Parse(SeatsTextBox.Text);
            Vehicle.DailyRate = decimal.Parse(DailyRateTextBox.Text);
            Vehicle.Mileage = int.Parse(MileageTextBox.Text);
            Vehicle.IsAvailable = IsAvailableCheckBox.IsChecked ?? true;
            Vehicle.ImagePath = $"/images/vehicles/{Vehicle.Brand.ToLower()}.jpg";

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(BrandTextBox.Text))
            {
                MessageBox.Show("La marque est requise", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ModelTextBox.Text))
            {
                MessageBox.Show("Le modèle est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(YearTextBox.Text, out _))
            {
                MessageBox.Show("L'année doit être un nombre valide", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (VehicleTypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Le type de véhicule est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(SeatsTextBox.Text, out _))
            {
                MessageBox.Show("Le nombre de places doit être un nombre valide", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(DailyRateTextBox.Text, out _))
            {
                MessageBox.Show("Le tarif journalier doit être un nombre valide", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}