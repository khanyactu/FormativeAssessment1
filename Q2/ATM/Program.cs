using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====\n");

        Console.Write("HI, WHAT IS YOUR NAME? ");
        string name = Console.ReadLine();

        Console.WriteLine($"\nWELCOME {name.ToUpper()}!");

        Console.Write("Enter account balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter withdrawal amount: ");
        double withdraw = Convert.ToDouble(Console.ReadLine());

        if (balance < withdraw)
        {
            Console.WriteLine("Insufficient funds. Transaction failed.");
        }
        else
        {
            double newBalance = balance - withdraw;
            Console.WriteLine("\nWithdrawal successful!");
            Console.WriteLine("Updated Balance: " + newBalance.ToString("F2"));
            Console.WriteLine("Transaction Time: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}