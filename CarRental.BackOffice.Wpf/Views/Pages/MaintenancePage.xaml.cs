using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.BackOffice.Wpf.Views.Dialogs;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class MaintenancePage : UserControl
    {
        private readonly MaintenanceAlertRepository _maintenanceRepository;

        public MaintenancePage()
        {
            InitializeComponent();
            _maintenanceRepository = App.ServiceProvider.GetRequiredService<MaintenanceAlertRepository>();
            LoadAlertsAsync();
        }

        private async void LoadAlertsAsync()
        {
            try
            {
                var alerts = await _maintenanceRepository.GetAllAsync();
                AlertsDataGrid.ItemsSource = alerts.ToList();
                AlertCountText.Text = $"{alerts.Count()} alerte(s)";

                var pending = alerts.Count(a => !a.IsResolved);
                PendingAlertsText.Text = $"{pending} en attente";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NewAlertButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new MaintenanceAlertDialog("");
            if (dialog.ShowDialog() == true)
            {
                LoadAlertsAsync();
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAlertsAsync();
        }
    }
}
