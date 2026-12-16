using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class PaymentWindow : Window
    {
        public PaymentWindow(double amount)
        {
            InitializeComponent();
            var vm = new PaymentViewModel(amount);
            vm.CloseRequested += (result) => { this.DialogResult = result; this.Close(); };
            this.DataContext = vm;
        }
    }
}