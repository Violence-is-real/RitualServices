using System.Windows;

namespace RitualServices.Views
{
    public partial class ClientDialog : Window
    {
        public Clients Result { get; private set; }

        public ClientDialog(Clients existing = null)
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
            Result = new Clients();

            if (existing != null)
            {
                FullNameBox.Text = existing.FullName;
                PhoneBox.Text = existing.Phone;
                EmailBox.Text = existing.Email;
                AddressBox.Text = existing.Address;
                Result.Id = existing.Id;
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text))
            { MessageBox.Show("Full name and phone required."); return; }

            Result.FullName = FullNameBox.Text.Trim();
            Result.Phone = PhoneBox.Text.Trim();
            Result.Email = EmailBox.Text.Trim();
            Result.Address = AddressBox.Text.Trim();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}