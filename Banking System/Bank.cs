using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingSystem
{
    public class Bank
    {
        private List<Customer> customers = new List<Customer>();
        private List<Account> accounts = new List<Account>();
        private List<Transaction> transactions = new List<Transaction>();

        private int nextCustomerID = 1;
        private int nextAccountID = 1;
        private int nextTransactionID = 1;

        public Customer LoggedInCustomer { get; private set; }

        public Bank()
        {
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            var john = new Customer(nextCustomerID++, "John Doe", "john@mail.com", "5551234567", "1234");
            customers.Add(john);

            var acc = new Account(nextAccountID++, john.CustomerID, AccountType.Checking, 5000m);
            accounts.Add(acc);
            john.Accounts.Add(acc);

            var t1 = new Transaction(nextTransactionID++, acc.AccountID, TransactionType.Deposit, 5000m, 5000m, "Opening balance");
            acc.Transactions.Add(t1);
            transactions.Add(t1);
        }

        public bool Login(string email, string password)
        {
            var customer = customers.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                c.Password == password);
            if (customer != null) { LoggedInCustomer = customer; return true; }
            return false;
        }

        public void Logout() { LoggedInCustomer = null; }

        public bool RegisterCustomer(string fullName, string email, string phone, string password, out string message)
        {
            if (customers.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            { message = "This email is already registered!"; return false; }
            customers.Add(new Customer(nextCustomerID++, fullName, email, phone, password));
            message = "Registration successful!";
            return true;
        }

        public List<Customer> GetAllCustomers() => customers;

        public Account OpenAccount(int customerID, AccountType type, decimal initialDeposit, out string message)
        {
            var customer = customers.FirstOrDefault(c => c.CustomerID == customerID);
            if (customer == null) { message = "Customer not found!"; return null; }
            if (initialDeposit < 0) { message = "Initial deposit cannot be negative!"; return null; }

            var acc = new Account(nextAccountID++, customerID, type, initialDeposit);
            accounts.Add(acc);
            customer.Accounts.Add(acc);

            if (initialDeposit > 0)
            {
                var t = new Transaction(nextTransactionID++, acc.AccountID, TransactionType.Deposit,
                    initialDeposit, initialDeposit, "Opening balance");
                acc.Transactions.Add(t);
                transactions.Add(t);
            }
            message = $"Account opened: {acc.AccountNumber}";
            return acc;
        }

        public List<Account> GetAccountsByCustomer(int customerID) =>
            accounts.Where(a => a.OwnerCustomerID == customerID).ToList();

        public List<Account> GetAllAccounts() => accounts;

        public bool Deposit(int accountID, decimal amount, string description, out string message)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountID == accountID);
            if (acc == null) { message = "Account not found!"; return false; }
            if (amount <= 0) { message = "Amount must be greater than zero!"; return false; }

            acc.Balance += amount;
            var t = new Transaction(nextTransactionID++, accountID, TransactionType.Deposit, amount, acc.Balance, description);
            acc.Transactions.Add(t);
            transactions.Add(t);
            message = $"${amount:N2} deposited. New balance: ${acc.Balance:N2}";
            return true;
        }

        public bool Withdraw(int accountID, decimal amount, string description, out string message)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountID == accountID);
            if (acc == null) { message = "Account not found!"; return false; }
            if (amount <= 0) { message = "Amount must be greater than zero!"; return false; }
            if (acc.Balance < amount) { message = "Insufficient balance!"; return false; }

            acc.Balance -= amount;
            var t = new Transaction(nextTransactionID++, accountID, TransactionType.Withdrawal, amount, acc.Balance, description);
            acc.Transactions.Add(t);
            transactions.Add(t);
            message = $"${amount:N2} withdrawn. New balance: ${acc.Balance:N2}";
            return true;
        }

        public bool Transfer(int fromAccountID, int toAccountID, decimal amount, string description, out string message)
        {
            if (fromAccountID == toAccountID) { message = "Cannot transfer to the same account!"; return false; }
            var from = accounts.FirstOrDefault(a => a.AccountID == fromAccountID);
            var to = accounts.FirstOrDefault(a => a.AccountID == toAccountID);
            if (from == null) { message = "Source account not found!"; return false; }
            if (to == null) { message = "Target account not found!"; return false; }
            if (amount <= 0) { message = "Amount must be greater than zero!"; return false; }
            if (from.Balance < amount) { message = "Insufficient balance!"; return false; }

            from.Balance -= amount;
            var t1 = new Transaction(nextTransactionID++, fromAccountID, TransactionType.Transfer,
                amount, from.Balance, $"Transfer to {to.AccountNumber} | {description}");
            from.Transactions.Add(t1); transactions.Add(t1);

            to.Balance += amount;
            var t2 = new Transaction(nextTransactionID++, toAccountID, TransactionType.Transfer,
                amount, to.Balance, $"Transfer from {from.AccountNumber} | {description}");
            to.Transactions.Add(t2); transactions.Add(t2);

            message = $"Transfer successful! ${amount:N2} sent.";
            return true;
        }

        public List<Transaction> GetTransactionsByAccount(int accountID) =>
            transactions.Where(t => t.AccountID == accountID).OrderByDescending(t => t.Date).ToList();

        public List<Transaction> GetAllTransactions() =>
            transactions.OrderByDescending(t => t.Date).ToList();

        public Account FindAccountByNumber(string accountNumber) =>
            accounts.FirstOrDefault(a => a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase));
    }
}