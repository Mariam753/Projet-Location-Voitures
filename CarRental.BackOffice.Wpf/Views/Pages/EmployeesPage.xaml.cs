using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using CarRental.Data.Repositories;
using CarRental.Domain.Entities;
using CarRental.BackOffice.Wpf.Views.Dialogs;

namespace CarRental.BackOffice.Wpf.Views.Pages
{
    public partial class EmployeesPage : UserControl
    {
        private readonly UserRepository _userRepository;

        public EmployeesPage()
        {
            InitializeComponent();
            _userRepository = App.ServiceProvider.GetRequiredService<UserRepository>();
            LoadEmployeesAsync();
        }

        private async void LoadEmployeesAsync()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                EmployeesDataGrid.ItemsSource = users.ToList();
                EmployeeCountText.Text = $"{users.Count()} employé(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new UserDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadEmployeesAsync();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.Tag as User;
            if (user != null)
            {
                var dialog = new Views.Dialogs.UserDialog(user);
                if (dialog.ShowDialog() == true)
                {
                    LoadEmployeesAsync();
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.Tag as User;
            if (user != null)
            {
                var result = MessageBox.Show(
                    $"Supprimer {user.FullName}?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _userRepository.DeleteAsync(user.UserId);
                        MessageBox.Show("Employé supprimé!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadEmployeesAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployeesAsync();
        }
    }
}
