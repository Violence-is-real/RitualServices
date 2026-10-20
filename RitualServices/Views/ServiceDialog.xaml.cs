using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RitualServices.Views
{
    public partial class ServiceDialog : Window
    {
        public Services Result { get; private set; }

        public ServiceDialog(List<Categories> categories, Services existing = null)
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            Result = new Services();
            CategoryCombo.ItemsSource = categories;

            if (existing != null)
            {
                NameBox.Text = existing.Name;
                DescBox.Text = existing.Description;
                PriceBox.Text = existing.Price.ToString();
                CategoryCombo.SelectedItem =
                    categories.FirstOrDefault(c => c.Id == existing.CategoryId);
                Result.Id = existing.Id;
            }
            else if (categories.Count > 0)
            {
                CategoryCombo.SelectedIndex = 0;
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            { MessageBox.Show("Введите имя."); return; }

            decimal price;
            if (!decimal.TryParse(PriceBox.Text, out price) || price < 0)
            { MessageBox.Show("Неправильно введеная цена."); return; }

            var cat = CategoryCombo.SelectedItem as Categories;
            if (cat == null)
            { MessageBox.Show("Выберите категорию."); return; }

            Result.Name = NameBox.Text.Trim();
            Result.Description = DescBox.Text.Trim();
            Result.Price = price;
            Result.CategoryId = cat.Id;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}