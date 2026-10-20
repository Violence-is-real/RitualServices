using System.Windows;
using RitualServices.Models;

namespace RitualServices.Views
{
    public partial class ChangePasswordWindow : Window
    {
        public ChangePasswordWindow()
        {
            InitializeComponent();
            this.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
            this.SetResourceReference(Window.ForegroundProperty, "TextBrush");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user == null) { Close(); return; }

            if (!PasswordHasher.Verify(OldBox.Password, user.PasswordHash, user.Salt))
            {
                MessageBox.Show("Старый пароль введен неверно.");
                return;
            }
            if (NewBox.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать 6 символов.");
                return;
            }
            if (NewBox.Password != ConfirmBox.Password)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            string hash, salt;
            PasswordHasher.CreateHash(NewBox.Password, out hash, out salt);

            var entity = Core.Context.Users.Find(user.Id);
            if (entity == null) return;
            entity.PasswordHash = hash;
            entity.Salt = salt;
            Core.Context.SaveChanges();

            // Обновим и объект в сессии
            user.PasswordHash = hash;
            user.Salt = salt;

            MessageBox.Show("Пароль поменян успешно.");
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}