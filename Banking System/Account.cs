using System;
using System.Collections.Generic;

namespace BankingSystem
{
    public enum AccountType
    {
        Checking,
        Savings
    }

    public class Account
    {
        public int AccountID { get; set; }
        public string AccountNumber { get; set; }
        public int OwnerCustomerID { get; set; }
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
        public DateTime OpenedDate { get; set; }
        public bool IsActive { get; set; }
        public List<Transaction> Transactions { get; set; }

        public Account()
        {
            Transactions = new List<Transaction>();
            OpenedDate = DateTime.Now;
            IsActive = true;
        }

        public Account(int id, int customerID, AccountType type, decimal initialBalance = 0)
        {
            AccountID = id;
            OwnerCustomerID = customerID;
            Type = type;
            Balance = initialBalance;
            AccountNumber = $"ACC-{10000 + id}";
            OpenedDate = DateTime.Now;
            IsActive = true;
            Transactions = new List<Transaction>();
        }

        public override string ToString()
        {
            return $"{AccountNumber} | {Type} | Balance: {Balance:C2}";
        }
    }
}