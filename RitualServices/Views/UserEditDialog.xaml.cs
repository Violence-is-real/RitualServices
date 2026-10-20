using RitualServices.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RitualServices.Views
{
    public partial class UserEditDialog : Window
    {
        public Users Result { get; private set; }

        public UserEditDialog(Users user = null, List<Roles> roles = null)
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            // Заполняем ComboBox ролями из базы данных
            RoleComboBox.ItemsSource = roles ?? Core.Context.Roles.ToList();

            if (user != null)
            {
                Result = user;
                LoginBox.Text = user.Login;
                FullNameBox.Text = user.FullName;
                EmailBox.Text = user.Email;
                PhoneBox.Text = user.Phone;
                RoleComboBox.SelectedValue = user.RoleId; // Устанавливаем текущую роль
            }
            else
            {
                Result = new Users();
                if (RoleComboBox.Items.Count > 0)
                    RoleComboBox.SelectedIndex = 0; // Выбор первой роли по умолчанию
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Логин, ФИО).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (RoleComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль пользователя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result.Login = LoginBox.Text.Trim();
            Result.FullName = FullNameBox.Text.Trim();
            Result.Email = EmailBox.Text?.Trim();
            Result.Phone = PhoneBox.Text?.Trim();
            Result.RoleId = (int)RoleComboBox.SelectedValue; // Сохраняем выбранный ID роли

            // Если это создание нового пользователя
            if (Result.Id == 0)
            {
                Result.PasswordHash = "default_hash";
                Result.Salt = "default_salt";
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}