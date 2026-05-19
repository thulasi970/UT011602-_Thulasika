using System.ComponentModel.Design;
using System.Security.Principal;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("UNI BANK");

            message();
            Showmenu();

            BankAccount account1 = new BankAccount("Thulasi", "2345", 4000);
            BankAccount account2 = new BankAccount("Roshni", "1234", 5000);
            BankAccount account3 = new BankAccount("Pirai", "5678", 2000);
            BankAccount account4 = new BankAccount("Setha", "6789", 3500);

            account1.accountobject();
            account2.accountobject();

            Console.WriteLine("************");


            account1.depositlogic();
            account2.depositlogic();    

            Console.WriteLine("************");

            account1.withdrawallogic();
            account2.withdrawallogic();

            Console.WriteLine("************");

            account1.getbalance();




            Console.Write("Bank Name");
            string name = Console.ReadLine();


            Console.WriteLine();

            Console.Write("Enter the account holder name");
            string account = Console.ReadLine();


            Console.WriteLine();

            Console.Write(" Enter the Account Number");
            string number = Console.ReadLine();


            Console.WriteLine();

            Console.Write("Enter the balance");
            decimal balance = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine(balance.ToString("F2"));


            Console.WriteLine();

            Console.Write("Enter the user name");
            string user = Console.ReadLine();


            Console.Write("Hi" + " " + user);
            Console.WriteLine();


            Console.Write("Enter the opening balance");
            decimal openingbalance = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine();

            accountdetails(name,account,number,balance);

            Console.Clear();

            bool exit = false;
            while (!exit)
            {


                Console.WriteLine("");

                Console.WriteLine("choose an option from the menu");
                int option;

                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    Console.WriteLine("Invalid Input please enter a number");
                    continue;
                }

                Console.WriteLine();

                switch (option)
                {
                    case 1:
                        Console.WriteLine("Account details ");
                        Console.WriteLine(" account holder : " + account);
                        Console.WriteLine(" Account number : " + number);
                        Console.WriteLine("  Account balance : " + balance.ToString("F2"));
                        break;
                    case 2:
                        Console.WriteLine("Check balance : " + balance.ToString("F2"));
                        break;
                    case 3:
                        Console.WriteLine("Deposit process");
                        depositlogic(ref balance);
                        break;
                    case 4:
                        Console.WriteLine("Withdraw process");
                        withdrawallogic(ref balance);
                        break;
                    case 5:
                        Console.WriteLine("Exit");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("You Entered an invalid option");
                        break;

                }

                Console.WriteLine("press any key to continue");
                Console.ReadKey();

            }


           

            

        static void message()
        {
            Console.WriteLine("=============");
            Console.WriteLine("Welcome our Bank");
            Console.WriteLine("=================");
        }

        static void Showmenu()
        {
        
                    Console.WriteLine("Banking App");
                    Console.WriteLine("1. View account");
                    Console.WriteLine("2. Check Balance");
                    Console.WriteLine("3. Deposit");
                    Console.WriteLine("4. Withdraw");
                    Console.WriteLine("5. Exit");
        }

        static void  accountdetails(string name , string account , string number, decimal balance )
        {

            Console.WriteLine(name);
            Console.WriteLine("=================");
            Console.WriteLine(account);
            Console.WriteLine(number);
            Console.WriteLine(balance);
            Console.WriteLine("=================");

        }

        static void depositlogic(ref decimal balance)
        {

            Console.Write("Enter the deposit amount");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                balance = balance + amount;
                Console.WriteLine("Deposit Successful");
                Console.WriteLine("Ubdated balance :" + balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }

        }
        static void withdrawallogic( ref decimal balance)
        {

                Console.Write("Enter the withdrawal amount");
                decimal withdrawamount = Convert.ToDecimal(Console.ReadLine());

                if (withdrawamount > 0)
                {
                    if (withdrawamount <= balance)
                    {
                        balance = balance - withdrawamount;
                        Console.WriteLine("Withdrawal Successfully");
                        Console.WriteLine("Remaining balance : " + withdrawamount.ToString("F2"));
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance");
                    }

                }
                else
                {
                    Console.WriteLine("Invalid amount");
                }


            }

        }


    }
    }

