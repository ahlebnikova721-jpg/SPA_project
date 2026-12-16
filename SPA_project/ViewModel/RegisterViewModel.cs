using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SPA_project.Data;

namespace SPA_project.ViewModel
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        private string _firstName = string.Empty;
        public string FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(); } }

        private string _lastName = string.Empty;
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }

        private string _email = string.Empty;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); } }

       
        private DateTime? _birthDate;
        public DateTime? BirthDate
        {
            get => _birthDate;
            set { _birthDate = value; OnPropertyChanged(); }
        }

        private string _password = string.Empty;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        private string _confirmPassword = string.Empty;
        public string ConfirmPassword { get => _confirmPassword; set { _confirmPassword = value; OnPropertyChanged(); } }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool>? CloseRequested;

        public RegisterViewModel()
        {
            RegisterCommand = new RelayCommand(_ => Register());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        private void Register()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Заполните Имя, Фамилию, Email и Пароль.", "Внимание");
                return;
            }

            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка");
                return;
            }

            if (_db.Users.Any(u => u.Email == Email))
            {
                MessageBox.Show("Пользователь с таким Email уже существует.", "Ошибка");
                return;
            }

            try
            {
                var newUser = new User
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Phone = Phone,
                    PasswordHash = Password,
                    RoleId = 3, 

                    BirthDate = BirthDate.HasValue ? BirthDate.Value.ToString("yyyy-MM-dd") : null
                };

                _db.Users.Add(newUser);
                _db.SaveChanges();

                CloseRequested?.Invoke(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка БД");
            }
        }
    }
}