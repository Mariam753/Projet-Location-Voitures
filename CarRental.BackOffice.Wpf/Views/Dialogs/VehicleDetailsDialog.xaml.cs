using System.Windows;
using CarRental.Domain.Entities;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class VehicleDetailsDialog : Window
    {
        public VehicleDetailsDialog(Vehicle vehicle)
        {
            InitializeComponent();
            DisplayDetails(vehicle);
        }

        private void DisplayDetails(Vehicle vehicle)
        {
            var details = $"ID: {vehicle.VehicleId}\n\n" +
                         $"Marque: {vehicle.Brand}\n" +
                         $"Modèle: {vehicle.Model}\n" +
                         $"Année: {vehicle.Year}\n" +
                         $"Immatriculation: {vehicle.RegistrationNumber}\n" +
                         $"Type: {vehicle.VehicleType?.Name}\n" +
                         $"Couleur: {vehicle.Color}\n" +
                         $"Places: {vehicle.Seats}\n" +
                         $"Tarif journalier: {vehicle.DailyRate:N2} MAD\n" +
                         $"Kilométrage: {vehicle.Mileage:N0} km\n" +
                         $"Disponible: {(vehicle.IsAvailable ? "Oui" : "Non")}\n" +
                         $"Date création: {vehicle.CreatedDate:dd/MM/yyyy}";

            DetailsTextBlock.Text = details;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}