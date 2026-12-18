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

            //dz13.1
            BankAccount71 acc = new BankAccount71();
            acc.AccountNumber = "40817810";
            acc.Balance = 2500.5m;
            acc.AccountType = AccountType71.Сберегательный;
            acc.Print();
            Console.WriteLine("Баланс через свойство: " + acc.Balance);

            //dz13.2
            BuildingCollection city = new BuildingCollection();
            city.Add(new Building(30, 10, 120, 4));
            city.Add(new Building(18, 6, 36, 2));
            city.Add(new Building(45, 15, 180, 3));

            Building found = city[2];
            if (found != null)
            {
                Console.WriteLine("Здание №" + found.Number + ", высота " + found.Height + ", этажей " + found.Floors);
            }

            if (city[99] == null)
            {
                Console.WriteLine("Здание №99 не найдено");
            }
        }
    }
}