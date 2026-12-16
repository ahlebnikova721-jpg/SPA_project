using System.Windows;
using SPA_project.ViewModel; // Убедись, что тут большая V

namespace SPA_project.View
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            this.DataContext = new AdminViewModel();
        }
    }
}