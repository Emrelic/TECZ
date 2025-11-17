using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using MuhasebeApp.Models;

namespace MuhasebeApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            txtUsername.Focus();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            await PerformLogin();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                _ = PerformLogin();
            }
        }

        private async Task PerformLogin()
        {
            txtError.Visibility = Visibility.Collapsed;
            
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                ShowError("Kullanıcı adı ve şifre boş olamaz!");
                return;
            }

            btnLogin.IsEnabled = false;
            
            try
            {
                var user = await App.DbContext.Users
                    .FirstOrDefaultAsync(u => u.Username == txtUsername.Text && u.IsActive);

                if (user != null && BCrypt.Net.BCrypt.Verify(txtPassword.Password, user.PasswordHash))
                {
                    App.CurrentUser = user;
                    user.LastLoginDate = DateTime.Now;
                    await App.DbContext.SaveChangesAsync();
                    
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    ShowError("Kullanıcı adı veya şifre hatalı!");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Bağlantı hatası: {ex.Message}");
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }

        private void GuestAccessButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = new User 
            { 
                Username = "guest",
                FullName = "Misafir Kullanıcı",
                IsAdmin = false,
                IsGuest = true
            };
            
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}