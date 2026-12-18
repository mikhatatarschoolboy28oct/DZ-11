using System;

namespace Tumakov14
{
    internal class Program
    {   
        //14.1
        // static void Main(string[] args)
        // {
        //     Console.OutputEncoding = System.Text.Encoding.UTF8;

        //     BankAccount account = new BankAccount(1, "Иванов", 1000);
        //     Console.WriteLine("Перед DumpToScreen");
        //     account.DumpToScreen();
        //     Console.WriteLine("После DumpToScreen");
        // }

        //14.2
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Rational r = new Rational(1, 2);
            Console.WriteLine("Число: " + r);

            // object[] attrs = typeof(Rational).GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
            // foreach (DeveloperInfoAttribute a in attrs)
            // {
            //     Console.WriteLine("Разработчик: " + a.Developer + ", дата: " + (a.Date ?? "не указана"));
            // }

            //dz14.1
            object[] info = typeof(BankAccount71).GetCustomAttributes(typeof(AuthorInfoAttribute), false);
            foreach (AuthorInfoAttribute a in info)
            {
                Console.WriteLine("Разработчик: " + a.Developer + ", организация: " + a.Organization);
            }
        }

        
        
    }
}