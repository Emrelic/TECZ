using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using MuhasebeApp.Views.Dialogs;

namespace MuhasebeApp.Views
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;

        public string CurrentUserName => App.CurrentUser?.FullName ?? "Misafir";
        public string CurrentDateTime => DateTime.Now.ToString("dd.MM.yyyy HH:mm");

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            InitializeTimer();
            CheckUserPermissions();
        }

        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) => 
            {
                OnPropertyChanged(nameof(CurrentDateTime));
            };
            _timer.Start();
        }

        private void CheckUserPermissions()
        {
            if (App.CurrentUser?.IsGuest == true)
            {
                // Misafir kullanıcılar için bazı butonları devre dışı bırak
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser?.IsAdmin == true)
            {
                var settingsWindow = new SettingsWindow();
                settingsWindow.Owner = this;
                settingsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Bu işlem için yetkiniz bulunmamaktadır.", 
                               "Yetki Hatası", 
                               MessageBoxButton.OK, 
                               MessageBoxImage.Warning);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Çıkmak istediğinizden emin misiniz?", 
                                        "Çıkış Onayı", 
                                        MessageBoxButton.YesNo, 
                                        MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void NewEntryButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Yeni kayıt penceresi açılacak...", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Raporlar penceresi açılacak...", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Dışa aktarma işlemi başlatılacak...", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AccountItemButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var accountCode = button?.Tag?.ToString();
            var accountName = button?.Content?.ToString();

            // Veri giriş penceresi açılacak
            var dataEntryWindow = new DataEntryWindow(accountCode, accountName);
            dataEntryWindow.Owner = this;
            dataEntryWindow.ShowDialog();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}