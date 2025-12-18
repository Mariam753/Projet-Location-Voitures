using System;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class ClientHistoryDialog : Window
    {
        private readonly RentalRepository _rentalRepository;

        public ClientHistoryDialog(int clientId)
        {
            InitializeComponent();
            _rentalRepository = App.ServiceProvider.GetRequiredService<RentalRepository>();
            LoadHistory(clientId);
        }

        private async void LoadHistory(int clientId)
        {
            try
            {
                var rentals = await _rentalRepository.GetRentalsByClientAsync(clientId);
                HistoryDataGrid.ItemsSource = rentals.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}