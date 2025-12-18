using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class PaymentsPage : UserControl
    {
        private readonly PaymentRepository _paymentRepository;

        public PaymentsPage()
        {
            InitializeComponent();
            _paymentRepository = App.ServiceProvider.GetRequiredService<PaymentRepository>();
            LoadPaymentsAsync();
        }

        private async void LoadPaymentsAsync()
        {
            try
            {
                var payments = await _paymentRepository.GetAllAsync();
                PaymentsDataGrid.ItemsSource = payments.ToList();
                PaymentCountText.Text = $"{payments.Count()} paiement(s)";

                var totalAmount = payments.Sum(p => p.Amount);
                TotalAmountText.Text = $"Total: {totalAmount:N2} MAD";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPaymentsAsync();
        }
    }
}
