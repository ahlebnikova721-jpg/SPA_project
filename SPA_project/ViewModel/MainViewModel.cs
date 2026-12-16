using SPA_project.Data;
using SPA_project.Models;
using SPA_project.View;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SPA_project.ViewModel
{
    public class ReviewDisplay
    {
        public string ClientName { get; set; }
        public string Comment { get; set; }
        public string CreateAt { get; set; }
        public int Rating { get; set; }
    }

    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<Service> ServicesList { get; set; }
        public ObservableCollection<Product> ProductsList { get; set; }
        public ObservableCollection<Master> MastersList { get; set; }
        public ObservableCollection<CartItem> CartItems { get; set; }
        public ObservableCollection<ReviewDisplay> ReviewsList { get; set; }

        private bool _isUserLoggedIn = false;
        public bool IsUserLoggedIn
        {
            get => _isUserLoggedIn;
            set { _isUserLoggedIn = value; OnPropertyChanged(nameof(IsUserLoggedIn)); }
        }

        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(nameof(CurrentUser)); }
        }

        public bool IsMaster => CurrentUser != null && CurrentUser.RoleId == 2;

        private string _userFullName = "Гость";
        public string UserFullName
        {
            get => _userFullName;
            set { _userFullName = value; OnPropertyChanged(nameof(UserFullName)); }
        }

        private string _scrollToSection;
        public string ScrollToSection
        {
            get => _scrollToSection;
            set { _scrollToSection = value; OnPropertyChanged(nameof(ScrollToSection)); }
        }

        public bool IsAdmin => CurrentUser != null && CurrentUser.RoleId == 1;

        private double _cartTotal;
        public double CartTotal
        {
            get => _cartTotal;
            set { _cartTotal = value; OnPropertyChanged(nameof(CartTotal)); }
        }

        private bool _isCartOpen = false;
        public bool IsCartOpen
        {
            get => _isCartOpen;
            set { _isCartOpen = value; OnPropertyChanged(nameof(IsCartOpen)); }
        }

        public ICommand OpenLoginCommand { get; }
        public ICommand BookServiceCommand { get; }
        public ICommand BuyProductCommand { get; }
        public ICommand ScrollToSectionCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand ToggleCartCommand { get; }
        public ICommand OpenScheduleCommand { get; }
        public ICommand OpenProfileCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand OpenMapCommand { get; }
        public ICommand OpenAdminPanelCommand { get; }

        public event Action RequestLoginWindow;

        public MainViewModel()
        {
            ServicesList = new ObservableCollection<Service>();
            ProductsList = new ObservableCollection<Product>();
            MastersList = new ObservableCollection<Master>();
            CartItems = new ObservableCollection<CartItem>();
            ReviewsList = new ObservableCollection<ReviewDisplay>();

            ScrollToSectionCommand = new RelayCommand(obj => ScrollToSection = obj?.ToString());
            ToggleCartCommand = new RelayCommand(obj => IsCartOpen = !IsCartOpen);
            OpenLoginCommand = new RelayCommand(obj => RequestLoginWindow?.Invoke());

            OpenProfileCommand = new RelayCommand(obj =>
            {
                if (CurrentUser != null)
                {
                    var profileWindow = new ProfileWindow(CurrentUser);
                    profileWindow.ShowDialog();
                }
            });

            LogoutCommand = new RelayCommand(obj =>
            {
                CurrentUser = null;
                UserFullName = "Гость";
                IsUserLoggedIn = false;
                IsCartOpen = false;
                CartItems.Clear();
                OnPropertyChanged(nameof(IsMaster));
                OnPropertyChanged(nameof(IsAdmin));
            });

            BuyProductCommand = new RelayCommand(obj =>
            {
                var product = obj as Product;
                if (product != null) MessageBox.Show($"Товар {product.Name} добавлен в корзину!", "Магазин");
            });

            BookServiceCommand = new RelayCommand(obj =>
            {
                if (!IsUserLoggedIn)
                {
                    MessageBox.Show("Чтобы записаться, войдите в профиль.", "Требуется вход");
                    RequestLoginWindow?.Invoke();
                    return;
                }

                if (obj is Service service && CurrentUser != null)
                {
                    var bookingWindow = new BookingWindow(service, CurrentUser);
                    bookingWindow.ShowDialog();
                }
            });

            OpenScheduleCommand = new RelayCommand(obj =>
            {
                if (CurrentUser != null)
                {
                    var scheduleWindow = new MasterScheduleWindow(CurrentUser);
                    scheduleWindow.ShowDialog();
                }
            });

            OpenAdminPanelCommand = new RelayCommand(obj =>
            {
                var adminWindow = new AdminWindow();
                adminWindow.ShowDialog();

                ServicesList.Clear();
                ProductsList.Clear();
                MastersList.Clear();
                ReviewsList.Clear();
                LoadData();
            });

            AddToCartCommand = new RelayCommand(obj =>
            {
                if (!IsUserLoggedIn)
                {
                    MessageBox.Show("Чтобы добавлять товары в корзину, пожалуйста, войдите или зарегистрируйтесь.", "Требуется вход");
                    RequestLoginWindow?.Invoke();
                    return;
                }

                if (obj is Product product)
                {
                    var existingItem = CartItems.FirstOrDefault(c => c.Product.Id == product.Id);
                    if (existingItem != null)
                    {
                        existingItem.Quantity++;
                        product.ButtonText = $"В корзине: {existingItem.Quantity}";
                    }
                    else
                    {
                        CartItems.Add(new CartItem { Product = product, Quantity = 1 });
                        product.ButtonText = "В корзине: 1";
                    }
                    RecalculateTotal();
                }
            });

            ToggleCartCommand = new RelayCommand(obj =>
            {
                if (!IsUserLoggedIn)
                {
                    MessageBox.Show("Ваша корзина пуста. Пожалуйста, войдите, чтобы делать покупки.", "Требуется вход");
                    RequestLoginWindow?.Invoke();
                    return;
                }
                IsCartOpen = !IsCartOpen;
            });

            RemoveFromCartCommand = new RelayCommand(obj =>
            {
                if (obj is CartItem item)
                {
                    CartItems.Remove(item);
                    if (item.Product != null) item.Product.ButtonText = "В корзину";
                    RecalculateTotal();
                }
            });

            CheckoutCommand = new RelayCommand(obj =>
            {
                if (CartItems.Count == 0)
                {
                    MessageBox.Show("Ваша корзина пуста.", "Внимание");
                    return;
                }

                var payWindow = new PaymentWindow(CartTotal);
                if (payWindow.ShowDialog() == true)
                {
                    using var db = new AppDbContext();
                    var order = new Order
                    {
                        ClientId = CurrentUser.Id,
                        OrderDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Status = "paid",
                        TotalPrice = CartTotal
                    };
                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var item in CartItems)
                    {
                        db.OrderItems.Add(new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = item.Product.Id,
                            Quantity = item.Quantity,
                            PriceAtTime = item.Product.Price ?? 0
                        });
                    }
                    db.SaveChanges();

                    MessageBox.Show("Заказ успешно оформлен и оплачен!\nОн появился в вашем личном кабинете.", "Успех");

                    CartItems.Clear();
                    RecalculateTotal();
                    IsCartOpen = false;
                }
            });

            OpenMapCommand = new RelayCommand(obj =>
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://yandex.ru/maps/65/novosibirsk/search/Spa%20новосибирск/?ll=82.874739%2C55.047023&sll=82.911914%2C55.055739&sspn=0.008189%2C0.007380&z=12.25",
                    UseShellExecute = true
                });
            });

            LoadData();
        }

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
            string firstName = user.FirstName ?? "";
            string lastName = user.LastName ?? "";

            UserFullName = string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName)
                            ? "Пользователь"
                            : $"{firstName} {lastName}".Trim();

            IsUserLoggedIn = true;
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsMaster));
        }

        private void RecalculateTotal()
        {
            CartTotal = CartItems.Sum(item => item.TotalPrice);
        }

        private void LoadData()
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    var services = context.Services.ToList();
                    var products = context.Products.ToList();
                    var masters = context.Masters.ToList();
                    var users = context.Users.ToList();

                    foreach (var s in services) ServicesList.Add(s);
                    foreach (var p in products) ProductsList.Add(p);

                    foreach (var m in masters)
                    {
                        var user = users.FirstOrDefault(u => u.Id == m.UserId);
                        if (user != null)
                        {
                            m.FullName = $"{user.FirstName} {user.LastName}";
                        }
                        MastersList.Add(m);
                    }

                    var reviews = context.Reviews.ToList();
                    foreach (var r in reviews)
                    {
                        var client = users.FirstOrDefault(u => u.Id == r.ClientId);
                        string clientName = "Анонимный клиент";
                        if (client != null)
                        {
                            clientName = $"{client.FirstName} {client.LastName}".Trim();
                            if (string.IsNullOrWhiteSpace(clientName)) clientName = "Клиент";
                        }

                        ReviewsList.Add(new ReviewDisplay
                        {
                            ClientName = clientName,
                            Comment = r.Comment ?? "Без комментария",
                            CreateAt = r.CreateAt,
                            Rating = r.Rating
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                }
            }
        }
    }
}