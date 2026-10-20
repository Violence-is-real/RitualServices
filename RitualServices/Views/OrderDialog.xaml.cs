using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RitualServices.Views
{
    public partial class OrderDialog : Window
    {
        public Orders Result { get; private set; }

        public OrderDialog(List<Clients> clients, List<Users> users,
                           List<Services> services, Orders existing = null)
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            Result = new Orders();

            ClientCombo.ItemsSource = clients;
            UserCombo.ItemsSource = users;
            ServiceList.ItemsSource = services;

            if (clients.Count > 0) ClientCombo.SelectedIndex = 0;
            if (users.Count > 0) UserCombo.SelectedIndex = 0;

            if (existing != null)
            {
                ClientCombo.SelectedItem = clients.FirstOrDefault(c => c.Id == existing.ClientId);
                UserCombo.SelectedItem = users.FirstOrDefault(u => u.Id == existing.UserId);

                foreach (ComboBoxItem item in StatusCombo.Items)
                {
                    if ((string)item.Content == existing.Status)
                    {
                        StatusCombo.SelectedItem = item;
                        break;
                    }
                }

                Result.Id = existing.Id;
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            var client = ClientCombo.SelectedItem as Clients;
            if (client == null) { MessageBox.Show("Выберите клиента."); return; }

            var user = UserCombo.SelectedItem as Users;
            if (user == null) { MessageBox.Show("Выберите менеджера."); return; }

            var statusItem = StatusCombo.SelectedItem as ComboBoxItem;
            var status = statusItem != null
                ? statusItem.Content.ToString()
                : "Новый";

            Result.ClientId = client.Id;
            Result.UserId = user.Id;
            Result.Status = status;

            // Считаем итог по выбранным услугам
            decimal total = 0m;
            foreach (var s in ServiceList.SelectedItems.OfType<Services>())
            {
                total += s.Price;
                Result.OrderDetails.Add(new OrderDetails
                {
                    ServiceId = s.Id,
                    Quantity = 1,
                    Price = s.Price
                });
            }
            Result.TotalAmount = total;

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}