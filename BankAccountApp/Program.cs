using System;

internal class Program
{
    private static void Main()
    {
        Account heikkisAccount = new Account("Heikki's account", 100.00);
        Account heikkisSwissAccount = new Account("Heikki's account in Switzerland", 1000000.00);

        while (true)
        {
            Console.WriteLine(" Bank Accounts ");
            Console.WriteLine("1) Show balances");
            Console.WriteLine("2) Deposit");
            Console.WriteLine("3) Withdraw");
            Console.WriteLine("0) Exit");
            Console.WriteLine();

            int choice = ReadInt("Choose: ");
            Console.WriteLine();

            if (choice == 0) return;

            if (choice == 1)
            {
                PrintBalances(heikkisAccount, heikkisSwissAccount);
            }
            else if (choice == 2)
            {
                Account acc = ChooseAccount(heikkisAccount, heikkisSwissAccount);
                double amount = ReadDouble("Enter amount to deposit: ");

                bool ok = acc.Deposit(amount);
                Console.WriteLine(ok ? "Deposit successful." : "Deposit failed (amount must be > 0).");
                Console.WriteLine($"Balance: {acc.Balance}");
            }
            else if (choice == 3)
            {
                Account acc = ChooseAccount(heikkisAccount, heikkisSwissAccount);
                double amount = ReadDouble("Enter amount to withdraw: ");

                bool ok = acc.Withdrawal(amount);
                Console.WriteLine(ok ? "Withdrawal successful." : "Withdrawal failed (wrong amount or not enough money).");
                Console.WriteLine($"Balance: {acc.Balance}");
            }
            else
            {
                Console.WriteLine("Wrong menu option.");
            }

            Console.WriteLine("\nPress Enter...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    private static void PrintBalances(Account a1, Account a2)
    {
        Console.WriteLine($"{a1.Name}: {a1.Balance}");
        Console.WriteLine($"{a2.Name}: {a2.Balance}");
    }

    private static Account ChooseAccount(Account a1, Account a2)
    {
        while (true)
        {
            Console.WriteLine("Choose account:");
            Console.WriteLine($"1) {a1.Name}");
            Console.WriteLine($"2) {a2.Name}");
            int n = ReadInt("Enter 1 or 2: ");

            if (n == 1) return a1;
            if (n == 2) return a2;

            Console.WriteLine("Wrong choice.\n");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int value)) return value;
            Console.WriteLine("Enter an integer number.");
        }
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (double.TryParse(s, out double value)) return value;
            Console.WriteLine("Enter a number.");
        }
    }
}
