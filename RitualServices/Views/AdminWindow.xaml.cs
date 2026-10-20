using Microsoft.Win32;
using RitualServices.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ChartThickness = DocumentFormat.OpenXml.Drawing.Charts.Thickness;

namespace RitualServices.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            Loaded += (s, e) => Reload();
        }

        // ---------------- Загрузка всех таблиц ----------------
        private void Reload()
        {
            ServicesGrid.ItemsSource = Core.Context.Services
                .AsNoTracking().Include("Categories").ToList();

            ClientsGrid.ItemsSource = Core.Context.Clients
                .AsNoTracking().ToList();

            OrdersGrid.ItemsSource = Core.Context.Orders
                .AsNoTracking()
                .Include("Clients").Include("Users")
                .ToList();
        }

        // ---------------- Универсальные кнопки ----------------
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            switch (Tabs.SelectedIndex)
            {
                case 0: AddService(); break;
                case 1: AddClient(); break;
                case 2: AddOrder(); break;
            }
            Reload();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            switch (Tabs.SelectedIndex)
            {
                case 0 when ServicesGrid.SelectedItem is Services s: EditService(s); break;
                case 1 when ClientsGrid.SelectedItem is Clients c: EditClient(c); break;
                case 2 when OrdersGrid.SelectedItem is Orders o: EditOrder(o); break;
            }
            Reload();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы точно хотите удалить эту запись?", "Confirmation",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            switch (Tabs.SelectedIndex)
            {
                case 0 when ServicesGrid.SelectedItem is Services s:
                    {
                        var entity = Core.Context.Services.Find(s.Id);
                        if (entity != null) Core.Context.Services.Remove(entity);
                        break;
                    }
                case 1 when ClientsGrid.SelectedItem is Clients c:
                    {
                        var entity = Core.Context.Clients.Find(c.Id);
                        if (entity != null) Core.Context.Clients.Remove(entity);
                        break;
                    }
                case 2 when OrdersGrid.SelectedItem is Orders o:
                    {
                        var entity = Core.Context.Orders.Find(o.Id);
                        if (entity != null) Core.Context.Orders.Remove(entity);
                        break;
                    }
            }
            Core.Context.SaveChanges();
            Reload();
        }

        private void AddService()
        {
            var cats = Core.Context.Categories.AsNoTracking().ToList();
            var dialog = new ServiceDialog(cats);
            if (dialog.ShowDialog() != true) return;

            Core.Context.Services.Add(new Services
            {
                Name = dialog.Result.Name,
                Description = dialog.Result.Description,
                Price = dialog.Result.Price,
                CategoryId = dialog.Result.CategoryId
            });
            Core.Context.SaveChanges();
        }
        private void EditService(Services s)
        {
            var cats = Core.Context.Categories.AsNoTracking().ToList();
            var dialog = new ServiceDialog(cats, s);
            if (dialog.ShowDialog() != true) return;

            var entity = Core.Context.Services.Find(s.Id);
            if (entity == null) return;
            entity.Name = dialog.Result.Name;
            entity.Description = dialog.Result.Description;
            entity.Price = dialog.Result.Price;
            entity.CategoryId = dialog.Result.CategoryId;
            Core.Context.SaveChanges();
        }
        private void AddClient()
        {
            var dialog = new ClientDialog();
            if (dialog.ShowDialog() != true) return;

            Core.Context.Clients.Add(new Clients
            {
                FullName = dialog.Result.FullName,
                Phone = dialog.Result.Phone,
                Email = dialog.Result.Email,
                Address = dialog.Result.Address
            });
            Core.Context.SaveChanges();
        }

        private void EditClient(Clients c)
        {
            var dialog = new ClientDialog(c);
            if (dialog.ShowDialog() != true) return;

            var entity = Core.Context.Clients.Find(c.Id);
            if (entity == null) return;
            entity.FullName = dialog.Result.FullName;
            entity.Phone = dialog.Result.Phone;
            entity.Email = dialog.Result.Email;
            entity.Address = dialog.Result.Address;
            Core.Context.SaveChanges();
        }
        private void AddOrder()
        {
            var clients = Core.Context.Clients.AsNoTracking().ToList();
            var users = Core.Context.Users.AsNoTracking().ToList();
            var services = Core.Context.Services.AsNoTracking().ToList();

            var dialog = new OrderDialog(clients, users, services);
            if (dialog.ShowDialog() != true) return;

            var order = new Orders
            {
                ClientId = dialog.Result.ClientId,
                UserId = dialog.Result.UserId,
                Status = dialog.Result.Status,
                OrderDate = DateTime.Now,
                TotalAmount = dialog.Result.TotalAmount
            };

            // Переносим детали заказа из диалога
            foreach (var d in dialog.Result.OrderDetails)
            {
                order.OrderDetails.Add(new OrderDetails
                {
                    ServiceId = d.ServiceId,
                    Quantity = d.Quantity,
                    Price = d.Price
                });
            }

            Core.Context.Orders.Add(order);
            Core.Context.SaveChanges();
        }

        private void EditOrder(Orders o)
        {
            var clients = Core.Context.Clients.AsNoTracking().ToList();
            var users = Core.Context.Users.AsNoTracking().ToList();
            var services = Core.Context.Services.AsNoTracking().ToList();

            var dialog = new OrderDialog(clients, users, services, o);
            if (dialog.ShowDialog() != true) return;

            var entity = Core.Context.Orders.Find(o.Id);
            if (entity == null) return;
            entity.ClientId = dialog.Result.ClientId;
            entity.UserId = dialog.Result.UserId;
            entity.Status = dialog.Result.Status;
            entity.TotalAmount = dialog.Result.TotalAmount;
            Core.Context.SaveChanges();
        }

        // ---------------- EXPORT ----------------
        private void ExportXlsx_Click(object sender, RoutedEventArgs e) { Export("xlsx"); }
        private void ExportDocx_Click(object sender, RoutedEventArgs e) { Export("docx"); }
        private void ExportPdf_Click(object sender, RoutedEventArgs e) { Export("pdf"); }

        private void Export(string kind)
        {
            var orders = Core.Context.Orders
                .AsNoTracking()
                .Include("Clients").Include("Users")
                .ToList();

            var dlg = new SaveFileDialog
            {
                FileName = "orders_" + DateTime.Now.ToString("yyyyMMdd_HHmm"),
                Filter = kind == "xlsx" ? "Excel|*.xlsx"
                       : kind == "docx" ? "Word|*.docx"
                       : "PDF|*.pdf"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                if (kind == "xlsx") ExportService.ExportOrdersToXlsx(orders, dlg.FileName);
                else if (kind == "docx") ExportService.ExportOrdersToDocx(orders, dlg.FileName);
                else ExportService.ExportOrdersToPdf(orders, dlg.FileName);

                MessageBox.Show("Экспорт завершен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message);
            }
        }

        // ---------------- STATISTICS ----------------
        private void Stats_Click(object sender, RoutedEventArgs e)
        {
            StatsPanel.Children.Clear();

            // Проверяем, есть ли вообще заказы
            var hasOrders = Core.Context.Orders.Any();
            var totalOrders = hasOrders ? Core.Context.Orders.Count() : 0;
            var totalRevenue = hasOrders ? Core.Context.Orders.Sum(o => o.TotalAmount) : 0m;

            var byStatus = Core.Context.Orders
                .AsNoTracking()
                .GroupBy(o => o.Status)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToList();

            // Исправлено навигационное свойство в зависимости от вашей модели ( Service / Services, Category / Categories )
            // Убедитесь, что здесь используется правильное имя связи из вашего класса OrderDetails
            var byCategory = Core.Context.OrderDetails
                .AsNoTracking()
                .Include("Services.Categories") // Проверьте: Service вместо Services и Category вместо Categories
                .GroupBy(d => d.Services != null && d.Services.Categories != null ? d.Services.Categories.Name : "Без категории")
                .Select(g => new { Name = g.Key, Total = g.Sum(x => x.Price * x.Quantity) })
                .ToList();

            StatsPanel.Children.Add(new TextBlock
            {
                Text = "Итоговые заказы: " + totalOrders,
                FontSize = 16,
                Margin = new Thickness(0, 4, 0, 4)
            });

            StatsPanel.Children.Add(new TextBlock
            {
                Text = "Общая выручка: " + totalRevenue.ToString("F2"),
                FontSize = 16,
                Margin = new Thickness(0, 4, 0, 12)
            });

            StatsPanel.Children.Add(new TextBlock
            {
                Text = "Заказы по статусу:",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 8, 0, 4)
            });

            if (byStatus.Any())
            {
                foreach (var s in byStatus)
                    StatsPanel.Children.Add(new TextBlock { Text = $"• {s.Key ?? "Не указан"}: {s.Count}" });
            }
            else
            {
                StatsPanel.Children.Add(new TextBlock { Text = "Нет данных по статусам" });
            }

            StatsPanel.Children.Add(new TextBlock
            {
                Text = "Выручка по заказам:",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 12, 0, 4)
            });

            if (byCategory.Any())
            {
                foreach (var c in byCategory)
                    StatsPanel.Children.Add(new TextBlock { Text = $"• {c.Name}: {c.Total.ToString("F2")}" });
            }
            else
            {
                StatsPanel.Children.Add(new TextBlock { Text = "Нет данных по категориям" });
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
            if (MessageBox.Show("Вы точно хотите выйти?", "Confirmation",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                SessionService.Logout();
                new MainWindow().Show();
                Close();
            }
        }
    }
}