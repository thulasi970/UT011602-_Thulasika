using System;
using System.Collections.Generic;

namespace BankApplication
{

    public class BankAccount
    {
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; private set; }

        public List<Transaction> Transactions { get; private set; } = new List<Transaction>();

        private static int transactionCounter = 0;

        public BankAccount(string holder, string number, decimal initialBalance)
        {
            AccountHolder = holder;
            AccountNumber = number;
            Balance = initialBalance;
        }

        public void AccountObject()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Holder Name   : {AccountHolder}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Balance       : {Balance:F2}");
            Console.WriteLine("--------------------------------");
        }

        public void DepositLogic()
        {
            Console.Write("Enter deposit amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                Balance += amount;
                transactionCounter++;

                Transactions.Add(new Transaction
                {
                    TransactionId = transactionCounter,
                    Date = DateTime.Now,
                    Amount = amount,
                    Type = "Deposit"
                });

                Console.WriteLine($"Deposited {amount:F2}. New Balance: {Balance:F2}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        public bool WithdrawLogic()
        {
            Console.Write("Enter withdrawal amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                transactionCounter++;

                Transactions.Add(new Transaction
                {
                    TransactionId = transactionCounter,
                    Date = DateTime.Now,
                    Amount = amount,
                    Type = "Withdrawal"
                });

                Console.WriteLine($"Withdrawn {amount:F2}. Remaining Balance: {Balance:F2}");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient balance or invalid amount.");
                return false;
            }
        }

        public void GetBalance()
        {
            Console.WriteLine($"Current Balance: {Balance:F2}");
        }

        public void ShowTransactions()
        {
            Console.WriteLine("\nTransaction History");

            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
            }
            else
            {
                foreach (var t in Transactions)
                {
                    Console.WriteLine($"{t.TransactionId}: {t.Type} of {t.Amount:F2} on {t.Date}");
                }
            }
        }

        public class Transaction
        {
            public int TransactionId { get; set; }
            public DateTime Date { get; set; }
            public decimal Amount { get; set; }
            public string Type { get; set; }
        }
    }
}
