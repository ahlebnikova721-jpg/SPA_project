using System.Windows;
using SPA_project.ViewModel;

namespace SPA_project.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (DataContext is MainViewModel vm)
            {
                // Подписываемся на просьбу открыть окно входа
                vm.RequestLoginWindow += () =>
                {
                    var loginWin = new LoginWindow();

                    // Если пользователь успешно вошел
                    if (loginWin.ShowDialog() == true && loginWin.CurrentUser != null)
                    {
                        // Передаем его в наш ViewModel, не создавая новых окон!
                        vm.SetCurrentUser(loginWin.CurrentUser);
                    }
                };
            }
        }
    }
}