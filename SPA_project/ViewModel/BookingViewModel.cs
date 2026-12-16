using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SPA_project.Data;

namespace SPA_project.ViewModel
{
    public class BookingViewModel : ViewModelBase
    {
        private readonly Service _service;
        private readonly User _currentUser;

        public List<Master> Masters { get; set; }
        public List<string> Times { get; set; }

        private Master _selectedMaster;
        public Master SelectedMaster
        {
            get => _selectedMaster;
            set { _selectedMaster = value; OnPropertyChanged(); }
        }

        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(); }
        }

        private string _selectedTime;
        public string SelectedTime
        {
            get => _selectedTime;
            set { _selectedTime = value; OnPropertyChanged(); }
        }

        public string ServiceName => _service.Name;
        public string ServicePrice => $"{_service.Price:N0} ₽";
        public string Prepayment => $"{(_service.Price / 2):N0} ₽"; // Предоплата 50%
                                                                    
        public DateTime MinDate { get; set; } = DateTime.Today;

        public ICommand ConfirmBookingCommand { get; }
        public ICommand CancelCommand { get; }

        public BookingViewModel(Service service, User user)
        {
            _service = service;
            _currentUser = user;

            MinDate = DateTime.Today; 
            SelectedDate = DateTime.Today; // ставим сегодня
            // мастера из бд
            using (var context = new AppDbContext())
            {
                var mastersFromDb = context.Masters.ToList();
                var usersFromDb = context.Users.ToList();

                foreach (var m in mastersFromDb)
                {
                    var u = usersFromDb.FirstOrDefault(usr => usr.Id == m.UserId);
                    if (u != null) m.FullName = $"{u.FirstName} {u.LastName}";
                }
                Masters = mastersFromDb;
            }

            Times = new List<string>();
            for (int i = 10; i <= 19; i++) Times.Add($"{i:00}:00");

            SelectedMaster = Masters.FirstOrDefault();
            SelectedTime = Times.FirstOrDefault();

            ConfirmBookingCommand = new RelayCommand(ConfirmBooking);
            CancelCommand = new RelayCommand(obj =>
            {
                CloseRequested?.Invoke(false);
            });
        }

        private void ConfirmBooking(object obj)
        {
            if (SelectedMaster == null || string.IsNullOrEmpty(SelectedTime))
            {
                MessageBox.Show("Выберите мастера и время.", "Внимание");
                return;
            }

            if (DateTime.TryParse($"{SelectedDate:yyyy-MM-dd} {SelectedTime}", out DateTime selectedDateTime))
            {
               
                if (selectedDateTime < DateTime.Now)
                {
                    MessageBox.Show("Вы не можете записаться на прошедшую дату или время. Пожалуйста, выберите будущую дату.", "Ошибка");
                    return; 
                }
            }
            else
            {
                MessageBox.Show("Некорректный формат даты.", "Ошибка");
                return;
            }
            
            try
            {
                double prepaymentSum = (_service.Price ?? 0) / 2;
                var payWindow = new SPA_project.View.PaymentWindow(prepaymentSum);

                if (payWindow.ShowDialog() == true)
                {
                    using var db = new AppDbContext();
                    var appointment = new Appointment
                    {
                        ClientId = _currentUser.Id,
                        MasterId = SelectedMaster.Id,
                        Status = "paid",
                        TotalPrice = _service.Price ?? 0,
                        CreatedAt = $"{SelectedDate:yyyy-MM-dd} {SelectedTime}:00"
                    };
                    db.Appointments.Add(appointment);
                    db.SaveChanges();

                    MessageBox.Show($"Оплата прошла успешно!\nВы записаны к мастеру {SelectedMaster.FullName} на {SelectedDate:dd.MM.yyyy} в {SelectedTime}.", "Успех");
                    CloseRequested?.Invoke(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при записи: {ex.Message}", "Ошибка");
            }
        }
        public event Action<bool> CloseRequested;
    }
}