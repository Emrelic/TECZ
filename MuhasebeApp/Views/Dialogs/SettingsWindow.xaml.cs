using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using MuhasebeApp.Models;

namespace MuhasebeApp.Views.Dialogs
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            await LoadUsers();
            await LoadAccounts();
            await LoadPermissionUsers();
        }

        private async Task LoadUsers()
        {
            try
            {
                var users = await App.DbContext.Users
                    .Where(u => !u.IsGuest)
                    .OrderBy(u => u.Username)
                    .ToListAsync();

                dgUsers.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı verileri yüklenemedi: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadAccounts()
        {
            try
            {
                var accounts = await App.DbContext.Accounts
                    .OrderBy(a => a.Code)
                    .ToListAsync();

                dgAccounts.ItemsSource = accounts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hesap verileri yüklenemedi: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadPermissionUsers()
        {
            try
            {
                var users = await App.DbContext.Users
                    .Where(u => !u.IsGuest)
                    .OrderBy(u => u.FullName)
                    .ToListAsync();

                cmbPermissionUser.ItemsSource = users;
                cmbPermissionUser.DisplayMemberPath = "FullName";
                cmbPermissionUser.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yetkilendirme kullanıcıları yüklenemedi: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MenuItem_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = sender as RadioButton;
            
            // Hide all panels
            pnlGeneral.Visibility = Visibility.Collapsed;
            pnlUsers.Visibility = Visibility.Collapsed;
            pnlAccounts.Visibility = Visibility.Collapsed;
            pnlPermissions.Visibility = Visibility.Collapsed;
            pnlDatabase.Visibility = Visibility.Collapsed;
            
            // Show selected panel
            if (radioButton == rbGeneral)
                pnlGeneral.Visibility = Visibility.Visible;
            else if (radioButton == rbUsers)
                pnlUsers.Visibility = Visibility.Visible;
            else if (radioButton == rbAccounts)
                pnlAccounts.Visibility = Visibility.Visible;
            else if (radioButton == rbPermissions)
                pnlPermissions.Visibility = Visibility.Visible;
            else if (radioButton == rbDatabase)
                pnlDatabase.Visibility = Visibility.Visible;
        }

        // User Management Events
        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            var addUserDialog = new AddUserDialog();
            addUserDialog.Owner = this;
            
            if (addUserDialog.ShowDialog() == true)
            {
                _ = LoadUsers();
            }
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = (int)button.Tag;
            
            MessageBox.Show($"Kullanıcı düzenleme penceresi açılacak. ID: {userId}", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void ResetPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = (int)button.Tag;
            
            var result = MessageBox.Show("Bu kullanıcının şifresini sıfırlamak istediğinizden emin misiniz?",
                                        "Şifre Sıfırlama",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var user = await App.DbContext.Users.FindAsync(userId);
                    if (user != null)
                    {
                        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                        await App.DbContext.SaveChangesAsync();
                        
                        MessageBox.Show("Şifre '123456' olarak sıfırlandı.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Şifre sıfırlama hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = (int)button.Tag;
            
            var result = MessageBox.Show("Bu kullanıcıyı silmek istediğinizden emin misiniz?",
                                        "Kullanıcı Silme",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var user = await App.DbContext.Users.FindAsync(userId);
                    if (user != null)
                    {
                        user.IsActive = false;
                        await App.DbContext.SaveChangesAsync();
                        await LoadUsers();
                        
                        MessageBox.Show("Kullanıcı deaktif edildi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kullanıcı silme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void PermissionUser_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbPermissionUser.SelectedValue == null)
                return;

            var userId = (int)cmbPermissionUser.SelectedValue;
            
            try
            {
                var permissions = await App.DbContext.UserPermissions
                    .Include(p => p.Account)
                    .Where(p => p.UserId == userId)
                    .Select(p => new
                    {
                        AccountCode = p.Account.Code,
                        AccountName = p.Account.Name,
                        CanView = p.CanView,
                        CanCreate = p.CanCreate,
                        CanEdit = p.CanEdit,
                        CanDelete = p.CanDelete
                    })
                    .ToListAsync();
                
                dgPermissions.ItemsSource = permissions;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yetki verileri yüklenemedi: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Database Events
        private void TestConnectionButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.DbContext.Database.CanConnect();
                MessageBox.Show("Veritabanı bağlantısı başarılı!", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackupButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Yedekleme özelliği yakında eklenecek.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RestoreButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Geri yükleme özelliği yakında eklenecek.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await App.DbContext.SaveChangesAsync();
                MessageBox.Show("Ayarlar kaydedildi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // Simple Add User Dialog
    public partial class AddUserDialog : Window
    {
        public AddUserDialog()
        {
            Title = "Yeni Kullanıcı Ekle";
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            
            // Simple UI for adding user
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            
            var txtUsername = new TextBox { Margin = new Thickness(10) };
            var txtFullName = new TextBox { Margin = new Thickness(10) };
            var txtPassword = new PasswordBox { Margin = new Thickness(10) };
            var chkIsAdmin = new CheckBox { Content = "Yönetici", Margin = new Thickness(10) };
            
            Grid.SetRow(txtUsername, 0);
            Grid.SetRow(txtFullName, 1);
            Grid.SetRow(txtPassword, 2);
            Grid.SetRow(chkIsAdmin, 3);
            
            var buttonPanel = new StackPanel 
            { 
                Orientation = Orientation.Horizontal, 
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(10)
            };
            
            var btnSave = new Button { Content = "Kaydet", Width = 80, Margin = new Thickness(5) };
            var btnCancel = new Button { Content = "İptal", Width = 80, Margin = new Thickness(5) };
            
            btnSave.Click += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Kullanıcı adı ve şifre boş olamaz!", "Uyarı");
                    return;
                }
                
                try
                {
                    var user = new User
                    {
                        Username = txtUsername.Text,
                        FullName = txtFullName.Text,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Password),
                        IsAdmin = chkIsAdmin.IsChecked == true,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };
                    
                    App.DbContext.Users.Add(user);
                    await App.DbContext.SaveChangesAsync();
                    
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kullanıcı ekleme hatası: {ex.Message}", "Hata");
                }
            };
            
            btnCancel.Click += (s, e) => DialogResult = false;
            
            buttonPanel.Children.Add(btnSave);
            buttonPanel.Children.Add(btnCancel);
            
            Grid.SetRow(buttonPanel, 4);
            
            grid.Children.Add(txtUsername);
            grid.Children.Add(txtFullName);
            grid.Children.Add(txtPassword);
            grid.Children.Add(chkIsAdmin);
            grid.Children.Add(buttonPanel);
            
            Content = grid;
        }
    }
}