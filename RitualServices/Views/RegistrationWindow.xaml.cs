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
                MessageBox.Show("All fields are required."); return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format."); return;
            }
            if (!Regex.IsMatch(phone, @"^[\d\+\-\(\) ]{5,20}$"))
            {
                MessageBox.Show("Invalid phone format."); return;
            }
            if (pwd.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters."); return;
            }
            if (pwd != pwd2)
            {
                MessageBox.Show("Passwords do not match."); return;
            }

            // --- Уникальность логина ---
            if (Core.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Login already exists."); return;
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

            MessageBox.Show("Registration successful!");    
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}