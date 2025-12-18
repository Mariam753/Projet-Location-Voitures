using CarRental.Domain.Entities;
using System.Windows;
namespace CarRental.BackOffice.Wpf.Views.Dialogs  // Correct namespace
{
    public partial class UserDialog : Window   // Enlevez 'public' si déjà présent ailleurs
    {
        private User user;

        public string UserName { get; private set; }
        public string UserEmail { get; private set; }

        public UserDialog(string name = "", string email = "")
        {
            InitializeComponent();
            NameTextBox.Text = name;
            EmailTextBox.Text = email;
            TitleText.Text = string.IsNullOrEmpty(name) ? "Nouvel utilisateur" : "Modifier utilisateur";
        }

        public UserDialog(User user)
        {
            this.user = user;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserName = NameTextBox.Text.Trim();
            UserEmail = EmailTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}