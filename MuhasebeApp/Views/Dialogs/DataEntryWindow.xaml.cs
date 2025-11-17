using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using MuhasebeApp.Models;

namespace MuhasebeApp.Views.Dialogs
{
    public partial class DataEntryWindow : Window, INotifyPropertyChanged
    {
        private readonly string _accountCode;
        private readonly string _accountName;
        private Account _currentAccount;
        private List<AccountEntry> _entries;

        public string AccountCode => _accountCode;
        public string AccountName => _accountName;
        
        public decimal TotalDebit => _entries?.Sum(e => e.DebitAmount) ?? 0;
        public decimal TotalCredit => _entries?.Sum(e => e.CreditAmount) ?? 0;
        public decimal NetBalance => TotalDebit - TotalCredit;
        public decimal Balance { get; set; }

        public DataEntryWindow(string accountCode, string accountName)
        {
            InitializeComponent();
            DataContext = this;
            
            _accountCode = accountCode;
            _accountName = accountName;
            
            InitializeForm();
            LoadData();
        }

        private void InitializeForm()
        {
            dpEntryDate.SelectedDate = DateTime.Now;
            cmbEntryType.SelectedIndex = 0;
        }

        private async void LoadData()
        {
            try
            {
                _currentAccount = await App.DbContext.Accounts
                    .FirstOrDefaultAsync(a => a.Code == _accountCode);

                if (_currentAccount != null)
                {
                    _entries = await App.DbContext.AccountEntries
                        .Where(e => e.AccountId == _currentAccount.Id && !e.IsDeleted)
                        .OrderByDescending(e => e.EntryDate)
                        .ThenByDescending(e => e.Id)
                        .ToListAsync();

                    dgEntries.ItemsSource = _entries;
                    UpdateTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri yükleme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                var entry = new AccountEntry
                {
                    AccountId = _currentAccount.Id,
                    EntryDate = dpEntryDate.SelectedDate ?? DateTime.Now,
                    DocumentNumber = txtDocumentNumber.Text,
                    Description = txtDescription.Text,
                    DebitAmount = ParseDecimal(txtDebitAmount.Text),
                    CreditAmount = ParseDecimal(txtCreditAmount.Text),
                    Type = GetSelectedEntryType(),
                    CreatedByUserId = App.CurrentUser?.Id ?? 1,
                    CreatedDate = DateTime.Now,
                    PeriodYear = DateTime.Now.Year,
                    PeriodMonth = DateTime.Now.Month
                };

                App.DbContext.AccountEntries.Add(entry);
                await App.DbContext.SaveChangesAsync();

                ClearForm();
                LoadData();
                
                MessageBox.Show("Kayıt başarıyla eklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (!dpEntryDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Lütfen tarih seçiniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            decimal debit = ParseDecimal(txtDebitAmount.Text);
            decimal credit = ParseDecimal(txtCreditAmount.Text);

            if (debit == 0 && credit == 0)
            {
                MessageBox.Show("Lütfen borç veya alacak tutarı giriniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (debit > 0 && credit > 0)
            {
                MessageBox.Show("Aynı anda hem borç hem alacak girişi yapılamaz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private EntryType GetSelectedEntryType()
        {
            return cmbEntryType.SelectedIndex switch
            {
                1 => EntryType.Opening,
                2 => EntryType.Closing,
                3 => EntryType.Adjustment,
                4 => EntryType.Transfer,
                _ => EntryType.Normal
            };
        }

        private void ClearForm()
        {
            txtDocumentNumber.Clear();
            txtDescription.Clear();
            txtDebitAmount.Clear();
            txtCreditAmount.Clear();
            dpEntryDate.SelectedDate = DateTime.Now;
            cmbEntryType.SelectedIndex = 0;
        }

        private void UpdateTotals()
        {
            OnPropertyChanged(nameof(TotalDebit));
            OnPropertyChanged(nameof(TotalCredit));
            OnPropertyChanged(nameof(NetBalance));
        }

        private decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            text = text.Replace(".", "").Replace(",", ".");
            return decimal.TryParse(text, out decimal result) ? result : 0;
        }

        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex(@"^[0-9,.-]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var entryId = (int)button.Tag;
            
            // Edit işlemi için dialog açılabilir
            MessageBox.Show($"Düzenleme özelliği yakında eklenecek. ID: {entryId}", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var entryId = (int)button.Tag;

            var result = MessageBox.Show("Bu kaydı silmek istediğinizden emin misiniz?", 
                                        "Silme Onayı", 
                                        MessageBoxButton.YesNo, 
                                        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var entry = await App.DbContext.AccountEntries.FindAsync(entryId);
                    if (entry != null)
                    {
                        entry.IsDeleted = true;
                        await App.DbContext.SaveChangesAsync();
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Excel'e aktarma özelliği yakında eklenecek.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Yazdırma özelliği yakında eklenecek.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}