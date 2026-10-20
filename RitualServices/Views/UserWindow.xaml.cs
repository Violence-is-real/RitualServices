using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using RitualServices.Models;

namespace RitualServices.Views
{
    public partial class UserWindow : Window
    {
        // Локальный кеш всех услуг — фильтрация и сортировка идут в памяти.
        private List<Services> _all = new List<Services>();

        public UserWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            _all = Core.Context.Services
                .AsNoTracking()
                .Include("Categories")   // подгружаем категорию — иначе Name будет null
                .ToList();

            // Заполняем выпадающий список категорий
            CategoryCombo.ItemsSource = new[] { "All" }
                .Concat(_all.Select(s => s.Categories != null ? s.Categories.Name : "")
                            .Distinct())
                .ToList();
            CategoryCombo.SelectedIndex = 0;

            ApplyFilter();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_all == null) return;

            IEnumerable<Services> result = _all;

            // --- Поиск ---
            var q = SearchBox != null ? SearchBox.Text.Trim() : null;
            if (!string.IsNullOrWhiteSpace(q))
            {
                result = result.Where(s =>
                    s.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (s.Description ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // --- Фильтр по категории ---
            if (CategoryCombo != null && CategoryCombo.SelectedItem is string cat && cat != "All")
            {
                result = result.Where(s => s.Categories != null && s.Categories.Name == cat);
            }

            // --- Сортировка ---
            if (SortCombo != null && SortCombo.SelectedIndex == 1)
                result = result.OrderBy(s => s.Price);
            else if (SortCombo != null && SortCombo.SelectedIndex == 2)
                result = result.OrderByDescending(s => s.Price);
            else
                result = result.OrderBy(s => s.Name);

            // ✅ Безопасное присваивание (если таблица еще не загружена, ошибки не будет)
            if (ServicesGrid != null)
            {
                ServicesGrid.ItemsSource = result.ToList();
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
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                SessionService.Logout();
                new MainWindow().Show();
                Close();
            }
        }
    }
}