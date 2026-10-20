using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RitualServices.Models;

namespace RitualServices.Views
{
    public partial class UserWindow : Window
    {
        private List<Clients> _allClients = new List<Clients>();

        public UserWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");

            LoadUsersData();
            LoadClientsData();
        }

        private void LoadUsersData()
        {
            try
            {
                var currentUsers = Core.Context.Users
                    .Include(u => u.Roles)
                    .ToList();
                ListUser.ItemsSource = currentUsers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClientsData()
        {
            try
            {
                // Загружаем список клиентов из таблицы Clients
                _allClients = Core.Context.Clients
                    .AsNoTracking()
                    .ToList();
                ClientsDataGrid.ItemsSource = _allClients;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClientSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ClientsDataGrid == null || !IsInitialized) return;

            string searchText = ClientSearchBox.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ClientsDataGrid.ItemsSource = _allClients;
            }
            else
            {
                ClientsDataGrid.ItemsSource = _allClients.Where(c =>
                    (c.FullName != null && c.FullName.ToLower().Contains(searchText)) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(searchText)) ||
                    (c.Email != null && c.Email.ToLower().Contains(searchText))
                ).ToList();
            }
        }

        private void fioFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUsers();
        }

        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUsers();
        }

        private void onlyAdminCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }

        private void onlyAdminCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }

        private void clearFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            fioFilterTextBox.Text = "";
            sortComboBox.SelectedIndex = 0;
            onlyAdminCheckBox.IsChecked = false;
            UpdateUsers();
        }

        private void UpdateUsers()
        {
            if (!IsInitialized) return;

            try
            {
                var currentUsers = Core.Context.Users
                    .Include(u => u.Roles)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(fioFilterTextBox.Text))
                {
                    currentUsers = currentUsers
                        .Where(x => x.FullName != null && x.FullName.ToLower().Contains(fioFilterTextBox.Text.ToLower()))
                        .ToList();
                }

                if (onlyAdminCheckBox.IsChecked == true)
                {
                    currentUsers = currentUsers
                        .Where(x => x.Roles != null && x.Roles.Name == "Admin")
                        .ToList();
                }

                if (sortComboBox.SelectedIndex == 0)
                {
                    ListUser.ItemsSource = currentUsers.OrderBy(x => x.FullName).ToList();
                }
                else
                {
                    ListUser.ItemsSource = currentUsers.OrderByDescending(x => x.FullName).ToList();
                }
            }
            catch (Exception)
            {
                // Игнорирование или обработка ошибок фильтрации
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            new ChangePasswordWindow().ShowDialog();
        }

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            var current = ThemeService.LoadSaved();
            ThemeService.Apply(current == "Dark" ? "Light" : "Dark");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы точно хотите выйти из учетной записи?", "Подтверждение выхода",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SessionService.Logout();
                new MainWindow().Show();
                Close();
            }
        }
    }
}