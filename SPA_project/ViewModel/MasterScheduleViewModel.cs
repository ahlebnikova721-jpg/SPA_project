using System.Collections.ObjectModel;
using System.Linq;
using SPA_project.Data;

namespace SPA_project.ViewModel
{
    public class MasterScheduleViewModel : ViewModelBase
    {
        public ObservableCollection<AppointmentDisplay> Appointments { get; set; }

        public MasterScheduleViewModel(User masterUser)
        {
            Appointments = new ObservableCollection<AppointmentDisplay>();

            using var db = new AppDbContext();

            var master = db.Masters.FirstOrDefault(m => m.UserId == masterUser.Id);
            if (master == null) return;

            var rawAppointments = db.Appointments.Where(a => a.MasterId == master.Id).ToList();
            var services = db.Services.ToList();
            var users = db.Users.ToList();

            foreach (var app in rawAppointments)
            {
                var client = users.FirstOrDefault(u => u.Id == app.ClientId);

                Appointments.Add(new AppointmentDisplay
                {
                    Date = app.CreatedAt,
                    ClientName = client != null ? $"{client.FirstName} {client.LastName}" : "Неизвестный клиент",
                    Status = app.Status == "pending" ? "Ожидает" : "Подтверждено",
                    Price = app.TotalPrice
                });
            }
        }
    }

    //класс для красивого вывода😍
    public class AppointmentDisplay
    {
        public string Date { get; set; }
        public string ClientName { get; set; }
        public string Status { get; set; }
        public double Price { get; set; }
    }
}