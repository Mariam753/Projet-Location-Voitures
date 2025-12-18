using System;
using System.Windows;
using CarRental.Domain.Entities;
using CarRental.Data.Services;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class ClientDialog : Window
    {
        public Client Client { get; private set; }
        private bool isEditMode = false;

        public ClientDialog(Client client = null)
        {
            InitializeComponent();

            if (client != null)
            {
                isEditMode = true;
                Client = client;
                LoadClientData();
                PasswordPanel.Visibility = Visibility.Collapsed;
                Title = "Modifier un client";
            }
            else
            {
                Client = new Client();
                Title = "Nouveau client";
            }
        }

        private void LoadClientData()
        {
            FirstNameTextBox.Text = Client.FirstName;
            LastNameTextBox.Text = Client.LastName;
            EmailTextBox.Text = Client.Email;
            PhoneTextBox.Text = Client.Phone;
            AddressTextBox.Text = Client.Address;
            CityTextBox.Text = Client.City;
            LicenseNumberTextBox.Text = Client.LicenseNumber;
            IsActiveCheckBox.IsChecked = Client.IsActive;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            Client.FirstName = FirstNameTextBox.Text.Trim();
            Client.LastName = LastNameTextBox.Text.Trim();
            Client.Email = EmailTextBox.Text.Trim();
            Client.Phone = PhoneTextBox.Text.Trim();
            Client.Address = AddressTextBox.Text.Trim();
            Client.City = CityTextBox.Text.Trim();
            Client.LicenseNumber = LicenseNumberTextBox.Text.Trim();
            Client.IsActive = IsActiveCheckBox.IsChecked ?? true;

            if (!isEditMode && !string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                Client.PasswordHash = PasswordHasher.HashPassword(PasswordBox.Password);
                Client.CreatedDate = DateTime.Now;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Le prénom est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Le nom est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("L'email est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!isEditMode && string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Le mot de passe est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}