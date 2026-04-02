using System;

namespace BankingSystem
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer
    }

    public class Transaction
    {
        public int TransactionID { get; set; }
        public int AccountID { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public Transaction() { }

        public Transaction(int id, int accountID, TransactionType type, decimal amount, decimal balanceAfter, string description = "")
        {
            TransactionID = id;
            AccountID = accountID;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Date = DateTime.Now;
            Description = description;
        }

        public string TypeText
        {
            get
            {
                switch (Type)
                {
                    case TransactionType.Deposit: return "Deposit";
                    case TransactionType.Withdrawal: return "Withdrawal";
                    case TransactionType.Transfer: return "Transfer";
                    default: return "Unknown";
                }
            }
        }

        public override string ToString()
        {
            return $"{Date:MM/dd/yyyy HH:mm} | {TypeText} | {Amount:C2} | Balance: {BalanceAfter:C2}";
        }
    }
}