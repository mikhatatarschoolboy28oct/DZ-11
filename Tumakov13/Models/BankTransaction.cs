using System;

namespace Tumakov13
{
    internal class BankTransaction
    {
        public DateTime Date { get; }
        public decimal Amount { get; }

        public BankTransaction(decimal amount)
        {
            Date = DateTime.Now;
            Amount = amount;
        }
    }
}