using System;

namespace Tumakov14
{
    enum AccountType71
    {
        Текущий,
        Сберегательный,
        Кредитный
    }

    [AuthorInfo("Смирнов Михаил", "КФУ")]
    class BankAccount71
    {
        private string accountNumber;
        private decimal balance;
        private AccountType71 accountType;

        public string AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        public decimal Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public AccountType71 AccountType
        {
            get { return accountType; }
            set { accountType = value; }
        }

        public void Print()
        {
            Console.WriteLine($"Баланс: {balance:F2}");
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Тип счета: {accountType}");
        }
    }
}