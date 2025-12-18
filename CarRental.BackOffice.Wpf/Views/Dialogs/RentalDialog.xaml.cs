using System.Windows;

namespace CarRental.BackOffice.Wpf.Views.Dialogs
{
    public partial class RentalDialog : Window
    {
        public RentalDialog()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClientTextBox.Text) ||
                string.IsNullOrWhiteSpace(VehicleTextBox.Text) ||
                StartDatePicker.SelectedDate == null ||
                EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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