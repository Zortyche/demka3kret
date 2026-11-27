using System;
using System.Windows;
namespace ShoeShopva
{
    public partial class MainWindow : Window
    {
        public MainWindow() { InitializeComponent(); }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var users = Database.Login(LoginBox.Text.Trim(), PasswordBox.Password);
                if (users.Rows.Count == 0)
                {
                    MessageBox.Show("Проверьте логин и пароль.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                OpenProducts(users.Rows[0]["fio"].ToString(), users.Rows[0]["role_name"].ToString());
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка данных", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void Guest_Click(object sender, RoutedEventArgs e) { OpenProducts("Гость", "Гость"); }
        private void OpenProducts(string name, string role)
        {
            Hide();
            try { new ProductsWindow(name, role) { Owner = this }.ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
            finally { PasswordBox.Clear(); Show(); }
        }
    }
}
