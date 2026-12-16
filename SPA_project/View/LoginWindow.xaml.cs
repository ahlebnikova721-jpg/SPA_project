using SPA_project.Data;
using SPA_project.ViewModel;
using System.Windows;

namespace SPA_project.View
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            var vm = new LoginViewModel();

            // Когда вход успешен
            vm.LoginSuccess += (user) =>
            {
                // Сохраняем вошедшего пользователя во временную переменную окна
                CurrentUser = user;
                this.DialogResult = true; // Говорим, что вход прошел успешно
                this.Close();
            };

            this.DataContext = vm;
        }

        // Свойство, чтобы передать пользователя в MainViewModel
        public User CurrentUser { get; private set; }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((System.Windows.Controls.PasswordBox)sender).Password;
        }
    }
}