using System;
using System.Collections.Generic;

namespace BankingSystem
{
    // Hesap türleri
    public enum AccountType
    {
        Checking,   // Vadesiz
        Savings     // Vadeli / Tasarruf
    }

    public class Account
    {
        public int AccountID { get; set; }
        public string AccountNumber { get; set; }   // Örn: "TRK-10001"
        public int OwnerCustomerID { get; set; }    // Hangi müşteriye ait
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
        public DateTime OpenedDate { get; set; }
        public bool IsActive { get; set; }

        // Bu hesaba ait tüm işlemler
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
            AccountNumber = $"TRK-{10000 + id}";
            OpenedDate = DateTime.Now;
            IsActive = true;
            Transactions = new List<Transaction>();
        }

        public override string ToString()
        {
            return $"{AccountNumber} | {Type} | Bakiye: {Balance:C2}";
        }
    }
}
