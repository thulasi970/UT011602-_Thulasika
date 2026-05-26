using System;

namespace BankApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("UNI BANK");

            Message();
            ShowMenu();

            BankAccount account1 = new BankAccount("Thulasi", "2345", 4000);
            BankAccount account2 = new BankAccount("Roshni", "1234", 5000);

            account1.AccountObject();
            account2.AccountObject();

            Console.WriteLine("****************");

           
            account1.DepositLogic();
            account2.DepositLogic();

            Console.WriteLine("****************");

            account1.WithdrawLogic();
            account2.WithdrawLogic();

            Console.WriteLine("****************");

            account1.GetBalance();

            Console.WriteLine();
            account1.ShowTransactions();

            bool exit = false;

            while (!exit)
            {
                ShowMenu();

                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (option)
                {
                    case 1:
                        account1.AccountObject();
                        break;

                    case 2:
                        account1.GetBalance();
                        break;

                    case 3:
                        account1.DepositLogic();
                        break;

                    case 4:
                        account1.WithdrawLogic();
                        break;
                    case 5:
                        account1.ShowTransactions();
                        break;
                    case 6:
                        Console.WriteLine("Thank you for using UNI BANK.");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void Message()
        {
            Console.WriteLine("====================");
            Console.WriteLine("Welcome to UNI BANK");
            Console.WriteLine("====================");
        }

        static void ShowMenu()
        {
            Console.WriteLine("\nBANK MENU");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");
        }
    }
}