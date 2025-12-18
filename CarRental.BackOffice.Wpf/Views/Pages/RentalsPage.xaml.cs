using CarRental.Data.Repositories;
using CarRental.Data.Services;
using CarRental.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarRental.BackOffice.Wpf.Views.Dialogs;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class RentalsPage : UserControl
    {
        private readonly RentalRepository _rentalRepository;

        public RentalsPage()
        {
            InitializeComponent();
            _rentalRepository = App.ServiceProvider.GetRequiredService<RentalRepository>();
            LoadRentalsAsync();
        }

        private async void LoadRentalsAsync()
        {
            try
            {
                var rentals = await _rentalRepository.GetAllAsync();
                RentalsDataGrid.ItemsSource = rentals.ToList();
                RentalCountText.Text = $"{rentals.Count()} location(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NewRentalButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RentalDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadRentalsAsync();
            }
        }

        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var rental = (sender as Button)?.Tag as Rental;
            if (rental != null)
            {
                var dialog = new RentalDetailsDialog(rental);
                dialog.ShowDialog();
            }
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {
            var rental = (sender as Button)?.Tag as Rental;
            if (rental != null)
            {
                try
                {
                    var pdfService = App.ServiceProvider.GetRequiredService<IPdfService>();
                    var pdfBytes = pdfService.GenerateRentalReceipt(rental);

                    var saveDialog = new Microsoft.Win32.SaveFileDialog
                    {
                        Filter = "PDF Files (*.pdf)|*.pdf",
                        FileName = $"Location-{rental.RentalId}.pdf"
                    };

                    if (saveDialog.ShowDialog() == true)
                    {
                        System.IO.File.WriteAllBytes(saveDialog.FileName, pdfBytes);
                        MessageBox.Show("PDF généré avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRentalsAsync();
        }
    }
}