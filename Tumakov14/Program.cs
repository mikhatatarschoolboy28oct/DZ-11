using System;

namespace Tumakov14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            BankAccount account = new BankAccount(1, "Иванов", 1000);
            Console.WriteLine("Перед DumpToScreen");
            account.DumpToScreen();
            Console.WriteLine("После DumpToScreen");
        }
    }
}