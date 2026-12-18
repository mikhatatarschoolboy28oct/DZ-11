using System.Collections.Generic;

namespace Tumakov13
{
    internal class BankAccount
    {
        private static int nextNumber = 1;
        private decimal balance;
        private List<BankTransaction> transactions = new List<BankTransaction>();

        public int Number { get; }
        public AccountType Type { get; }
        public string Holder { get; set; }

        public BankAccount(string holder, decimal balance, AccountType type)
        {
            Number = nextNumber;
            nextNumber++;
            Holder = holder;
            this.balance = balance;
            Type = type;
        }

        public decimal Balance
        {
            get { return balance; }
        }

        public void Deposit(decimal amount)
        {
            balance = balance + amount;
            transactions.Add(new BankTransaction(amount));
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                return false;
            }
            balance = balance - amount;
            transactions.Add(new BankTransaction(-amount));
            return true;
        }

        public List<BankTransaction> Transactions
        {
            get { return transactions; }
        }

        public BankTransaction this[int index]
        {
            get { return transactions[index]; }
        }

        public override string ToString()
        {
            return "Счёт №" + Number + ", держатель: " + Holder + ", тип: " + Type + ", баланс: " + balance;
        }
    }
}