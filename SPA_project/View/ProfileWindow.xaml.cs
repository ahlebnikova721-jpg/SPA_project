using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow(SPA_project.Data.User user)
        {
            InitializeComponent();
            this.DataContext = new ProfileViewModel(user);
        }
    }
}