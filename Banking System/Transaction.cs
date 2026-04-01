using System;

namespace BankingSystem
{
    // İşlem türleri
    public enum TransactionType
    {
        Deposit,    // Para yatırma
        Withdrawal, // Para çekme
        Transfer    // Transfer
    }

    public class Transaction
    {
        public int TransactionID { get; set; }
        public int AccountID { get; set; }          // İşlemin yapıldığı hesap
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }   // İşlem sonrası bakiye
        public DateTime Date { get; set; }
        public string Description { get; set; }     // Açıklama / not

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
                    case TransactionType.Deposit:    return "💰 Yatırma";
                    case TransactionType.Withdrawal: return "💸 Çekme";
                    case TransactionType.Transfer:   return "🔄 Transfer";
                    default: return "Bilinmiyor";
                }
            }
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy HH:mm} | {TypeText} | {Amount:C2} | Bakiye: {BalanceAfter:C2}";
        }
    }
}
