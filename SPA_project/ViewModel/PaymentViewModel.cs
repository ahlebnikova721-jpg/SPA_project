using System;
using System.Windows;
using System.Windows.Input;

namespace SPA_project.ViewModel
{
    public class PaymentViewModel : ViewModelBase
    {
        public string AmountText { get; set; }

        private string _cardNumber;
        public string CardNumber
        {
            get => _cardNumber;
            set { _cardNumber = value; OnPropertyChanged(); }
        }

        private string _expiryDate;
        public string ExpiryDate
        {
            get => _expiryDate;
            set { _expiryDate = value; OnPropertyChanged(); }
        }

        public ICommand PayCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool> CloseRequested;

        public PaymentViewModel(double amount)
        {
            AmountText = $"{amount:N0} ₽";

            PayCommand = new RelayCommand(obj =>
            {
                if (string.IsNullOrWhiteSpace(CardNumber) || CardNumber.Length < 16)
                {
                    MessageBox.Show("Введите корректный номер карты (16 цифр).", "Ошибка");
                    return;
                }
                if (string.IsNullOrWhiteSpace(ExpiryDate) || !ExpiryDate.Contains("/"))
                {
                    MessageBox.Show("Введите срок действия (ММ/ГГ).", "Ошибка");
                    return;
                }

                MessageBox.Show("Оплата прошла успешно!\nСредства списаны.", "Чек об оплате");
                CloseRequested?.Invoke(true);
            });

            CancelCommand = new RelayCommand(obj => CloseRequested?.Invoke(false));
        }
    }
}