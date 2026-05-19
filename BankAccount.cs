using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankApplication
{
    public class BankAccount
    {
        public string accountholder;
        public string accountnumber;
        private decimal accountbalance;

        public BankAccount(string Accountholder, string Accountnumber, decimal balance)
        {
            accountholder = Accountholder;
            accountnumber = Accountnumber;
            accountbalance = balance;
        }
        public void accountobject()
        {
            Console.WriteLine("Account details ");
            Console.WriteLine(" account holder : " + accountholder);
            Console.WriteLine(" Account number : " + accountnumber);
            Console.WriteLine("  Account balance : " + accountbalance.ToString("F2"));
        }

        public void depositlogic()
        {

            Console.Write("Enter the deposit amount");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                accountbalance = accountbalance + amount;
                Console.WriteLine("Deposit Successful");
                Console.WriteLine("Ubdated balance :" + accountbalance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }

        }

        public void withdrawallogic()
        {

            Console.Write("Enter the withdrawal amount");
            decimal withdrawamount = Convert.ToDecimal(Console.ReadLine());

            if (withdrawamount > 0)
            {
                if (withdrawamount <= accountbalance)
                {
                    accountbalance = accountbalance - withdrawamount;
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

        public bool withdrawllogic1()
        {
            Console.Write("Enter the withdrawal amount");
            decimal withdrawamount = Convert.ToDecimal(Console.ReadLine());

            if (withdrawamount > 0)
            {
                if (withdrawamount <= accountbalance)
                {
                    accountbalance = accountbalance - withdrawamount;
                    Console.WriteLine("Withdrawal Successfully");
                    Console.WriteLine("Remaining balance : " + withdrawamount.ToString("F2"));
                    return true;
                }
                else
                {
                    Console.WriteLine("Insufficient balance");
                    return false;
                }

            }
            else
            {
                Console.WriteLine("Invalid amount");
                return false;
            }
        }

        public decimal getbalance()
        {
            return accountbalance;
        }
        
        
   



    }

}

        

    

        
    
