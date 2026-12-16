using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            var vm = new RegisterViewModel();

            // Подписываемся на событие из ViewModel
            vm.CloseRequested += (result) =>
            {
                this.DialogResult = result; // Возвращаем true в LoginViewModel
                this.Close();
            };

            this.DataContext = vm;
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm) vm.Password = ((System.Windows.Controls.PasswordBox)sender).Password;
        }

        private void TxtConfirmPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm) vm.ConfirmPassword = ((System.Windows.Controls.PasswordBox)sender).Password;
        }
    }
}