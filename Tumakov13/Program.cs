using System;

namespace Tumakov13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            BankAccount account = new BankAccount("Иванов", 1000, AccountType.Current);
            Console.WriteLine(account);

            account.Holder = "Петров";
            account.Deposit(500);
            account.Withdraw(200);
            Console.WriteLine(account);

            Console.WriteLine("Номер: " + account.Number);
            Console.WriteLine("Тип: " + account.Type);

            Console.WriteLine("Операции:");
            foreach (BankTransaction t in account.Transactions)
            {
                Console.WriteLine(t.Date + " " + t.Amount);
            }

            Console.WriteLine();
            Console.WriteLine("Через индексатор:");
            Console.WriteLine("Первая операция: " + account[0].Amount);
            Console.WriteLine("Вторая операция: " + account[1].Amount);

            for (int i = 0; i < account.Transactions.Count; i++)
            {
                Console.WriteLine(i + ": " + account[i].Date + " " + account[i].Amount);
            }

            BankAccount71 acc = new BankAccount71();
            acc.AccountNumber = "40817810";
            acc.Balance = 2500.5m;
            acc.AccountType = AccountType71.Сберегательный;
            acc.Print();
            Console.WriteLine("Баланс через свойство: " + acc.Balance);
        }
    }
}