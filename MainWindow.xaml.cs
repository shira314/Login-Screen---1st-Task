using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LOGINPROJECTSHIRA
{
    
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
            }

            private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            {
                string password = PasswordBox.Password;
                PasswordStrengthBar.Value = CalculatePasswordStrength(password);
                ValidateForm();
            }

            private void TermsCheckBox_Changed(object sender, RoutedEventArgs e)
            {
                ValidateForm();
            }

            private void ValidateForm()
            {
                bool isNameValid = !string.IsNullOrWhiteSpace(NameTextBox.Text);
                bool isEmailValid = Regex.IsMatch(EmailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                bool isPasswordValid = PasswordBox.Password.Length >= 6;
                bool isDOBSelected = DOBPicker.SelectedDate.HasValue;
                bool isGenderSelected = GenderComboBox.SelectedIndex > 0;
                bool isTermsChecked = TermsCheckBox.IsChecked == true;

                RegisterButton.IsEnabled = isNameValid && isEmailValid && isPasswordValid
                    && isDOBSelected && isGenderSelected && isTermsChecked;
            }

            private int CalculatePasswordStrength(string password)
            {
                int score = 0;

                if (password.Length >= 6) score += 20;
                if (Regex.IsMatch(password, @"[a-z]")) score += 20;
                if (Regex.IsMatch(password, @"[A-Z]")) score += 20;
                if (Regex.IsMatch(password, @"[0-9]")) score += 20;
                if (Regex.IsMatch(password, @"[\W_]")) score += 20;

                return score;
            }

            private void RegisterButton_Click(object sender, RoutedEventArgs e)
            {
                string name = NameTextBox.Text.Trim();
                string email = EmailTextBox.Text.Trim();
                string dob = DOBPicker.SelectedDate?.ToShortDateString() ?? "";
                string gender = (GenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                MessageBox.Show(
                    $"🎉 Registration Successful!\n\n" +
                    $"👤 Name: {name}\n" +
                    $"📧 Email: {email}\n" +
                    $"🎂 DOB: {dob}\n" +
                    $"🚻 Gender: {gender}",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                ClearForm();
            }

            private void ClearForm()
            {
                NameTextBox.Text = string.Empty;
                EmailTextBox.Text = string.Empty;
                PasswordBox.Password = string.Empty;
                PasswordStrengthBar.Value = 0;
                DOBPicker.SelectedDate = null;
                GenderComboBox.SelectedIndex = 0;
                TermsCheckBox.IsChecked = false;
                RegisterButton.IsEnabled = false;
            }
        }
    }

