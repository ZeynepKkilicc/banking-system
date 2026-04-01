using System;
using System.Collections.Generic;

namespace BankingSystem
{
    public class Customer
    {
        // Her müşterinin benzersiz ID'si
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public DateTime CreatedDate { get; set; }

        // Müşterinin birden fazla hesabı olabilir
        public List<Account> Accounts { get; set; }

        public Customer()
        {
            Accounts = new List<Account>();
            CreatedDate = DateTime.Now;
        }

        public Customer(int id, string fullName, string email, string phone, string password)
        {
            CustomerID = id;
            FullName = fullName;
            Email = email;
            Phone = phone;
            Password = password;
            CreatedDate = DateTime.Now;
            Accounts = new List<Account>();
        }

        public override string ToString()
        {
            return $"[{CustomerID}] {FullName} - {Email}";
        }
    }
}
