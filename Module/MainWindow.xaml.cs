using System;
using System.Windows;

namespace Module
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Login.Focus();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Core.SignIn(Login.Text.Trim(), Password.Password))
                {
                    Core.Error("Проверьте логин и пароль, затем повторите вход.");
                    Password.Clear();
                    return;
                }
                ShowCatalog();
            }
            catch (Exception ex) { Core.Error(ex.GetBaseException().Message); }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            ShowCatalog();
        }

        private void ShowCatalog()
        {
            try
            {
                var catalog = new CatalogWindow();
                Hide();
                catalog.ShowDialog();
            }
            catch (Exception ex)
            {
                Core.Error("Проверьте подключение к Obuv_M3. " + ex.GetBaseException().Message);
            }
            finally
            {
                Login.Clear();
                Password.Clear();
                Core.CurrentUser = null;
                Core.Reset();
                Show();
                Login.Focus();
            }
        }
    }
}
