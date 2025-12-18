using CarRental.BackOffice.Wpf.Helpers;
using CarRental.Data.Repositories;
using CarRental.Data.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CarRental.BackOffice.Wpf.Views
{
    public partial class LoginWindow : Window
    {
        private readonly UserRepository _userRepository;

        public LoginWindow()
        {
            InitializeComponent();
            _userRepository = App.ServiceProvider.GetRequiredService<UserRepository>();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorMessage.Visibility = Visibility.Collapsed;

                // Validation
                if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
                {
                    ShowError("Veuillez saisir votre email");
                    return;
                }

                if (string.IsNullOrEmpty(PasswordBox.Password))
                {
                    ShowError("Veuillez saisir votre mot de passe");
                    return;
                }

                // Désactiver le bouton pendant la connexion
                var loginButton = sender as Button;
                loginButton.IsEnabled = false;
                loginButton.Content = "CONNEXION EN COURS...";

                // Authentification
                var passwordHash = PasswordHasher.HashPassword(PasswordBox.Password);
                var user = await _userRepository.AuthenticateAsync(EmailTextBox.Text, passwordHash);

                if (user == null)
                {
                    ShowError("Email ou mot de passe incorrect");
                    loginButton.IsEnabled = true;
                    loginButton.Content = "SE CONNECTER";
                    return;
                }

                // Enregistrer l'utilisateur courant
                CurrentUser.User = user;

                // Ouvrir la fenêtre principale
                var mainWindow = App.ServiceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();

                // Fermer la fenêtre de connexion
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Erreur de connexion: {ex.Message}");
                var loginButton = sender as Button;
                if (loginButton != null)
                {
                    loginButton.IsEnabled = true;
                    loginButton.Content = "SE CONNECTER";
                }
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Contactez l'administrateur système pour réinitialiser votre mot de passe.",
                "Mot de passe oublié", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                LoginButton_Click(null, null);
            }
        }
    }
}