using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class BookingWindow : Window
    {
        public BookingWindow(SPA_project.Data.Service service, SPA_project.Data.User user)
        {
            InitializeComponent();
            var vm = new BookingViewModel(service, user);

            vm.CloseRequested += (result) =>
            {
                this.DialogResult = result;
                this.Close();
            };

            this.DataContext = vm;
        }
    }
}