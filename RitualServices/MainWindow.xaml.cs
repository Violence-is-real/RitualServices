using RitualServices.Models;
using RitualServices.Views;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RitualServices;

namespace RitualServices
{
    public partial class MainWindow : Window
    {
        private readonly RitualServices.Models.CaptchaGenerator _captcha = new RitualServices.Models.CaptchaGenerator();
        private int _failedAttempts;

        public MainWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // 1) Если уже было 3 неудачи — проверяем капчу
            if (_failedAttempts >= 3 && !_captcha.Validate(CaptchaBox.Text))
            {
                MessageBox.Show("Invalid captcha. Try again.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                RefreshCaptcha();
                return;
            }

            var login = LoginBox.Text.Trim();
            var pwd = PasswordBox.Password;

            // 2) Простая валидация
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd))
            {
                MessageBox.Show("Login and password are required.", "Validation");
                return;
            }

            // 3) Поиск пользователя
            var user = Core.Context.Users
                .AsNoTracking()
                .FirstOrDefault(u => u.Login == login);

            if (user == null || !RitualServices.Models.PasswordHasher.Verify(pwd, user.PasswordHash, user.Salt))
            {
                _failedAttempts++;
                MessageBox.Show($"Invalid login or password. Attempts: {_failedAttempts}/3", "Error");

                if (_failedAttempts >= 3)
                {
                    CaptchaPanel.Visibility = Visibility.Visible;
                    RefreshCaptcha();
                }
                return;
            }

            // 4) Успех
            SessionService.CurrentUser = user;
            MessageBox.Show($"Welcome, {user.FullName}!", "Success");

            // 5) Открываем окно по роли
            Window next = user.RoleId == 2 ? (Window)new AdminWindow() : new UserWindow();
            next.Show();
            Close();
        }

        private void RefreshCaptcha()
        {
            CaptchaImage.Source = _captcha.Generate();
            CaptchaBox.Clear();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegistrationWindow().ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirmation",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}