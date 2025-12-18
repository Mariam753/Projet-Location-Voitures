using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class ClientsPage : UserControl
    {
        private readonly ClientRepository _clientRepository;

        public ClientsPage()
        {
            InitializeComponent();
            _clientRepository = App.ServiceProvider.GetRequiredService<ClientRepository>();
            LoadClientsAsync();
        }

        private async void LoadClientsAsync()
        {
            try
            {
                var clients = await _clientRepository.GetAllAsync();
                ClientsDataGrid.ItemsSource = clients.ToList();
                ClientCountText.Text = $"{clients.Count()} client(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
