using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class MasterScheduleWindow : Window
    {
        public MasterScheduleWindow(SPA_project.Data.User masterUser)
        {
            InitializeComponent();
            this.DataContext = new MasterScheduleViewModel(masterUser);
        }
    }
}