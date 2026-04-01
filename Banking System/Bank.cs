using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingSystem
{
    // Tüm banka mantığını yöneten merkezi sınıf
    public class Bank
    {
        // Tüm veriler bellekte tutulur (in-memory)
        private List<Customer> customers = new List<Customer>();
        private List<Account> accounts = new List<Account>();
        private List<Transaction> transactions = new List<Transaction>();

        private int nextCustomerID = 1;
        private int nextAccountID = 1;
        private int nextTransactionID = 1;

        // Giriş yapmış müşteri
        public Customer LoggedInCustomer { get; private set; }

        public Bank()
        {
            // Başlangıçta örnek veri ekle
            LoadSampleData();
        }

        // ─── ÖRNEK VERİ ───────────────────────────────────────────────
        private void LoadSampleData()
        {
            // Admin hesabı
            var admin = new Customer(nextCustomerID++, "Admin User", "admin@bank.com", "05001234567", "admin123");
            customers.Add(admin);

            // Örnek müşteri
            var ali = new Customer(nextCustomerID++, "Ali Yılmaz", "ali@mail.com", "05321112233", "1234");
            customers.Add(ali);

            // Ali'ye hesap aç
            var acc = new Account(nextAccountID++, ali.CustomerID, AccountType.Checking, 5000m);
            accounts.Add(acc);
            ali.Accounts.Add(acc);

            // Örnek işlem geçmişi
            var t1 = new Transaction(nextTransactionID++, acc.AccountID, TransactionType.Deposit, 5000m, 5000m, "Açılış bakiyesi");
            acc.Transactions.Add(t1);
            transactions.Add(t1);
        }

        // ─── GİRİŞ / ÇIKIŞ ────────────────────────────────────────────
        public bool Login(string email, string password)
        {
            var customer = customers.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                c.Password == password);

            if (customer != null)
            {
                LoggedInCustomer = customer;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            LoggedInCustomer = null;
        }

        // ─── MÜŞTERİ İŞLEMLERİ ────────────────────────────────────────
        public bool RegisterCustomer(string fullName, string email, string phone, string password, out string message)
        {
            if (customers.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                message = "Bu e-posta zaten kayıtlı!";
                return false;
            }

            var newCustomer = new Customer(nextCustomerID++, fullName, email, phone, password);
            customers.Add(newCustomer);
            message = "Kayıt başarılı!";
            return true;
        }

        public List<Customer> GetAllCustomers() => customers;

        // ─── HESAP İŞLEMLERİ ──────────────────────────────────────────
        public Account OpenAccount(int customerID, AccountType type, decimal initialDeposit, out string message)
        {
            var customer = customers.FirstOrDefault(c => c.CustomerID == customerID);
            if (customer == null) { message = "Müşteri bulunamadı!"; return null; }

            if (initialDeposit < 0) { message = "Açılış bakiyesi negatif olamaz!"; return null; }

            var acc = new Account(nextAccountID++, customerID, type, initialDeposit);
            accounts.Add(acc);
            customer.Accounts.Add(acc);

            if (initialDeposit > 0)
            {
                var t = new Transaction(nextTransactionID++, acc.AccountID, TransactionType.Deposit,
                    initialDeposit, initialDeposit, "Açılış bakiyesi");
                acc.Transactions.Add(t);
                transactions.Add(t);
            }

            message = $"Hesap açıldı: {acc.AccountNumber}";
            return acc;
        }

        public List<Account> GetAccountsByCustomer(int customerID)
        {
            return accounts.Where(a => a.OwnerCustomerID == customerID).ToList();
        }

        public List<Account> GetAllAccounts() => accounts;

        // ─── PARA İŞLEMLERİ ───────────────────────────────────────────
        public bool Deposit(int accountID, decimal amount, string description, out string message)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountID == accountID);
            if (acc == null) { message = "Hesap bulunamadı!"; return false; }
            if (amount <= 0)  { message = "Tutar 0'dan büyük olmalı!"; return false; }

            acc.Balance += amount;
            var t = new Transaction(nextTransactionID++, accountID, TransactionType.Deposit,
                amount, acc.Balance, description);
            acc.Transactions.Add(t);
            transactions.Add(t);

            message = $"{amount:C2} yatırıldı. Yeni bakiye: {acc.Balance:C2}";
            return true;
        }

        public bool Withdraw(int accountID, decimal amount, string description, out string message)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountID == accountID);
            if (acc == null) { message = "Hesap bulunamadı!"; return false; }
            if (amount <= 0)  { message = "Tutar 0'dan büyük olmalı!"; return false; }
            if (acc.Balance < amount) { message = "Yetersiz bakiye!"; return false; }

            acc.Balance -= amount;
            var t = new Transaction(nextTransactionID++, accountID, TransactionType.Withdrawal,
                amount, acc.Balance, description);
            acc.Transactions.Add(t);
            transactions.Add(t);

            message = $"{amount:C2} çekildi. Yeni bakiye: {acc.Balance:C2}";
            return true;
        }

        public bool Transfer(int fromAccountID, int toAccountID, decimal amount, string description, out string message)
        {
            if (fromAccountID == toAccountID) { message = "Aynı hesaba transfer yapılamaz!"; return false; }

            var from = accounts.FirstOrDefault(a => a.AccountID == fromAccountID);
            var to   = accounts.FirstOrDefault(a => a.AccountID == toAccountID);

            if (from == null) { message = "Kaynak hesap bulunamadı!"; return false; }
            if (to == null)   { message = "Hedef hesap bulunamadı!"; return false; }
            if (amount <= 0)  { message = "Tutar 0'dan büyük olmalı!"; return false; }
            if (from.Balance < amount) { message = "Yetersiz bakiye!"; return false; }

            // Gönderen
            from.Balance -= amount;
            var t1 = new Transaction(nextTransactionID++, fromAccountID, TransactionType.Transfer,
                amount, from.Balance, $"Transfer → {to.AccountNumber} | {description}");
            from.Transactions.Add(t1);
            transactions.Add(t1);

            // Alan
            to.Balance += amount;
            var t2 = new Transaction(nextTransactionID++, toAccountID, TransactionType.Transfer,
                amount, to.Balance, $"Transfer ← {from.AccountNumber} | {description}");
            to.Transactions.Add(t2);
            transactions.Add(t2);

            message = $"Transfer başarılı! {amount:C2} gönderildi.";
            return true;
        }

        // ─── İŞLEM GEÇMİŞİ ───────────────────────────────────────────
        public List<Transaction> GetTransactionsByAccount(int accountID)
        {
            return transactions.Where(t => t.AccountID == accountID)
                               .OrderByDescending(t => t.Date)
                               .ToList();
        }

        public List<Transaction> GetAllTransactions()
        {
            return transactions.OrderByDescending(t => t.Date).ToList();
        }

        // ─── YARDIMCI ─────────────────────────────────────────────────
        public Account FindAccountByNumber(string accountNumber)
        {
            return accounts.FirstOrDefault(a =>
                a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase));
        }
    }
}
