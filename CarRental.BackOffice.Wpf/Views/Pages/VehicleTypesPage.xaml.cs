using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class VehicleTypesPage : UserControl
    {
        private readonly VehicleTypeRepository _vehicleTypeRepository;

        public VehicleTypesPage()
        {
            InitializeComponent();
            _vehicleTypeRepository = App.ServiceProvider.GetRequiredService<VehicleTypeRepository>();
            LoadTypesAsync();
        }

        private async void LoadTypesAsync()
        {
            try
            {
                var types = await _vehicleTypeRepository.GetAllAsync();
                TypesDataGrid.ItemsSource = types.ToList();
                TypeCountText.Text = $"{types.Count()} type(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadTypesAsync();
        }
    }
}