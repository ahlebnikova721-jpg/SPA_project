using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SPA_project.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SPA_project.View;

namespace SPA_project.ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand OpenRegisterCommand { get; }

        public event System.Action<User> LoginSuccess;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => Login());
            OpenRegisterCommand = new RelayCommand(_ => Register());
        }

        private void Login()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Введите Email и пароль!", "Внимание");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                var user = db.Users.FirstOrDefault(u =>
                    u.Email != null && u.PasswordHash != null &&
                    u.Email == Email && u.PasswordHash == Password);

                if (user != null)
                {
                    LoginSuccess?.Invoke(user);
                }
                else
                {
                    MessageBox.Show("Неверный Email или пароль.", "Ошибка входа");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}\n{ex.InnerException?.Message}", "Ошибка");
            }
        }

        private void Register()
        {
            var registerWindow = new RegisterWindow();
            if (registerWindow.ShowDialog() == true)
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех");
            }
        }
    }
}