using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.Domain.Entities;
using System.Windows;
using CarRental.BackOffice.Wpf.Views.Pages;
using CarRental.BackOffice.Wpf.Views.Dialogs;


namespace CarRental.BackOffice.Wpf.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Page par défaut au démarrage
            ContentArea.Content = new DashboardPage();
            UserNameText.Text = "Admin";
            LoadStatistics();
        }

        // =========================
        // MENU BUTTONS
        // =========================

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new DashboardPage();
            StatusText.Text = "Tableau de bord";
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ClientsPage();
            StatusText.Text = "Gestion des clients";
        }

        private void VehiclesButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new VehiclesPage();
            StatusText.Text = "Gestion des véhicules";
        }

        private void VehicleTypesButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new VehicleTypesPage();
            StatusText.Text = "Types de véhicules";
        }

        private void RentalsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new RentalsPage();
            StatusText.Text = "Gestion des locations";
        }

        private void PaymentsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new PaymentsPage();
            StatusText.Text = "Gestion des paiements";
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new EmployeesPage();
            StatusText.Text = "Gestion des employés";
        }

        private void MaintenanceButton_Click(object sender, RoutedEventArgs e)
        {
            // Exemple d'ouverture de dialog
            var maintenanceDialog = new MaintenanceAlertDialog("Alerte entretien pour le véhicule ABC-123");
            maintenanceDialog.ShowDialog();
            StatusText.Text = "Alertes entretien";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vraiment vous déconnecter ?", "Déconnexion", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes) Close();
        }

        // =========================
        // STATISTIQUES (FAKE POUR TEST)
        // =========================

        private void LoadStatistics()
        {
            // Ici tu peux lier à un ViewModel ou DB
            // Pour test :
        }
    }
}
