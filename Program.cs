using System;

namespace SimpleATM
{
    class Program
    {
        static decimal balance = 0m;

        static void Main(string[] args)
        {
            bool isRunning = true;

            Console.WriteLine("Welcome. We are at your service.");
            Console.WriteLine("Your #1 Trusted Banking Partner!");
            Console.WriteLine("--------------------------------");

            while (isRunning)
            {
                Console.WriteLine("\nPlease select an option:");
                Console.WriteLine("1. View Account Balance");
                Console.WriteLine("2. Make a Deposit");
                Console.WriteLine("3. Withdraw Funds");
                Console.WriteLine("4. Exit");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CheckBalance();
                        break;
                    case "2":
                        Deposit();
                        break;
                    case "3":
                        Withdraw();
                        break;
                    case "4":
                        Console.WriteLine("Thank you for banking with us. Goodbye!");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        static void CheckBalance()
        {
            Console.WriteLine($"\nYour current balance is: PHP {balance}");
        }

        static void Deposit()
        {
            Console.Write("\nEnter amount to deposit: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Successfully deposited PHP {amount}.");
                Console.WriteLine($"New Balance: PHP {balance}");
            }
            else
            {
                Console.WriteLine("Invalid amount. Transaction cancelled.");
            }
        }

        static void Withdraw()
        {
            Console.Write("\nEnter amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Successfully withdrew PHP {amount}.");
                    Console.WriteLine($"Remaining Balance: PHP {balance}");
                }
                else
                {
                    Console.WriteLine("Insufficient funds.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount. Transaction cancelled.");
            }
        }
    }
}