using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InvoiceManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new LoginView();
        }
        private void OnLoginBtnClicked(object sender, RoutedEventArgs e)
        {
            var passwordEntered = PasswordBox.Password;
            string envPw = Environment.GetEnvironmentVariable("InvoiceManagement");
            switch (envPw)
            {
                case null:
                    MessageBox.Show("Переменная среды не найдена");
                    break;
                case var pw when pw == passwordEntered:
                    MessageBox.Show("Введён правильный пароль");
                    break;
                default:
                    MessageBox.Show("Введён неправилльный пароль");
                    break;

            }

        }
    }
}