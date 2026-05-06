using System;


namespace BankManagementSystem.Entities
{
    // in a relation with Account (1:M)
    // - Each transaction belongs to one account, but an account can have many transactions
    public class Transaction
    {
        public int Id { get; set; }
        public string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public string Note { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }
    }
}
