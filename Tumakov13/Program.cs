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
        }
    }
}