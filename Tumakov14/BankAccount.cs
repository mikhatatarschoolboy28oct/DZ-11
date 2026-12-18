using System;
using System.Diagnostics;

namespace Tumakov14
{
    internal class BankAccount
    {
        public int Number { get; }
        public decimal Balance { get; private set; }
        public string Holder { get; set; }

        public BankAccount(int number, string holder, decimal balance)
        {
            Number = number;
            Holder = holder;
            Balance = balance;
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("Счёт №" + Number);
            Console.WriteLine("Держатель: " + Holder);
            Console.WriteLine("Баланс: " + Balance);
        }
    }
}