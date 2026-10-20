using DocumentFormat.OpenXml.Spreadsheet;
using RitualServices.Models;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using RitualServices;
namespace RitualServices.Views
{
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var fullName = FullNameBox.Text.Trim();
            var login = LoginBox.Text.Trim();
            var email = EmailBox.Text.Trim();
            var phone = PhoneBox.Text.Trim();
            var pwd = PwdBox.Password;
            var pwd2 = PwdConfirmBox.Password;

            // --- Проверки ---
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Заполните все поля."); return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Почта введена неправильно."); return;
            }
            if (!Regex.IsMatch(phone, @"^[\d\+\-\(\) ]{5,20}$"))
            {
                MessageBox.Show("Телефон введен неправильно."); return;
            }
            if (pwd.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов."); return;
            }
            if (pwd != pwd2)
            {
                MessageBox.Show("Пароли не совпадают."); return;
            }

            // --- Уникальность логина ---
            if (Core.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Логин уже существует."); return;
            }

            // --- Хэширование и сохранение ---
            string hash, salt;
            PasswordHasher.CreateHash(pwd, out hash, out salt);

            Core.Context.Users.Add(new Users
            {
                Login = login,
                PasswordHash = hash,
                Salt = salt,
                RoleId = 1,
                FullName = fullName,
                Email = email,
                Phone = phone
            });
            Core.Context.SaveChanges();

            MessageBox.Show("Регистрация завершена!");    
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}