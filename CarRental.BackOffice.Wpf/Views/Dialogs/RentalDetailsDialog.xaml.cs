using System.Windows;
using CarRental.Domain.Entities;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class RentalDetailsDialog : Window
    {
        public RentalDetailsDialog(Rental rental)
        {
            InitializeComponent();
            DisplayDetails(rental);
        }

        private void DisplayDetails(Rental rental)
        {
            var details = $"ID Location: {rental.RentalId}\n\n" +
                         $"Client: {rental.Client?.FirstName} {rental.Client?.LastName}\n" +
                         $"Email: {rental.Client?.Email}\n" +
                         $"Téléphone: {rental.Client?.Phone}\n\n" +
                         $"Véhicule: {rental.Vehicle?.Brand} {rental.Vehicle?.Model}\n" +
                         $"Immatriculation: {rental.Vehicle?.RegistrationNumber}\n\n" +
                         $"Date début: {rental.StartDate:dd/MM/yyyy}\n" +
                         $"Date fin: {rental.EndDate:dd/MM/yyyy}\n" +
                         $"Montant total: {rental.TotalAmount:N2} MAD\n\n" +
                         $"Statut: {rental.Status}\n" +
                         $"Date création: {rental.CreatedDate:dd/MM/yyyy HH:mm}\n";

            if (!string.IsNullOrWhiteSpace(rental.Notes))
                details += $"\nNotes: {rental.Notes}";

            DetailsTextBlock.Text = details;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}