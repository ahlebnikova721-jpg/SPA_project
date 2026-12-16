using System;
using System.Collections.ObjectModel;
using System.Linq;
using SPA_project.Data;

namespace SPA_project.ViewModel
{
    public class ProfileViewModel : ViewModelBase
    {
        private readonly User _currentUser;

       
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string BirthDate { get; set; }
        public ObservableCollection<OrderDisplay> UserOrders { get; set; }

        public ObservableCollection<AppointmentDisplay> UserAppointments { get; set; }

        public ProfileViewModel(User user)
        {
            _currentUser = user;

            FullName = $"{user.FirstName} {user.LastName}".Trim();
            Email = user.Email ?? "Не указан";
            Phone = user.Phone ?? "Не указан";

            BirthDate = string.IsNullOrWhiteSpace(user.BirthDate) ? "Не указана" : user.BirthDate;

            UserAppointments = new ObservableCollection<AppointmentDisplay>();

            
            using var db = new AppDbContext();

            var appointments = db.Appointments.Where(a => a.ClientId == user.Id).ToList();
            var masters = db.Masters.ToList();
            var users = db.Users.ToList();

            foreach (var app in appointments)
            {
                var master = masters.FirstOrDefault(m => m.Id == app.MasterId);
                var masterUser = master != null ? users.FirstOrDefault(u => u.Id == master.UserId) : null;

                string masterName = masterUser != null ? $"{masterUser.FirstName} {masterUser.LastName}" : "Не назначен";

                string status = "Ожидает";

                if (DateTime.TryParse(app.CreatedAt, out DateTime appointmentDate))
                {
                    if (appointmentDate < DateTime.Now)
                    {
                        status = "Завершено";
                    }
                    else if (app.Status == "pending")
                    {
                        status = "Ожидает оплаты";
                    }
                    else
                    {
                        status = "Подтверждено";
                    }
                }
                else
                {
                    status = app.Status == "pending" ? "Ожидает" : "Подтверждено";
                }

                UserAppointments.Add(new AppointmentDisplay
                {
                    Date = app.CreatedAt,
                    ClientName = masterName,
                    Status = status,
                    Price = app.TotalPrice
                });

                UserOrders = new ObservableCollection<OrderDisplay>();

                var orders = db.Orders.Where(o => o.ClientId == user.Id).ToList();

                foreach (var order in orders)
                {
                    DateTime orderDate = DateTime.Parse(order.OrderDate);
                    DateTime pickupDate = orderDate.AddDays(2);

                    UserOrders.Add(new OrderDisplay
                    {
                        OrderNumber = order.Id.ToString(),
                        Date = order.OrderDate,
                        Total = order.TotalPrice,
                        PickupDate = pickupDate.ToString("dd.MM.yyyy")
                    });
                }
            }
        }
        public class OrderDisplay
        {
            public string OrderNumber { get; set; }
            public string Date { get; set; }
            public double Total { get; set; }
            public string PickupDate { get; set; } 
        }
    }
}