using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace object_oriented_program_test
{
    public abstract class BankAccount
    {
        protected int accountNumber;
        protected double balance;
        protected Customer customerOwner;

        public BankAccount(int accountNumber, Customer customerOwner)
        {
            this.accountNumber = accountNumber;
            this.customerOwner = customerOwner;
            this.balance = 0;
        }

        public int GetAccountNumber()
        {
            return accountNumber;
        }

        public double GetBalance()
        {
            return balance;
        }

        public Customer GetCustomerOwner()
        {
            return customerOwner;
        }

        public void Deposit(double amount)
        {
            balance += amount;
        }

        public void Deposit(double amount, string date)
        {
            balance += amount;
            Console.WriteLine("Deposit date: " + date);
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Not enough balance");
            }
        }

        public virtual void PrintBalance()
        {
            Console.WriteLine("Balance: " + balance);
        }
    }
}
