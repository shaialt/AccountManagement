using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace object_oriented_program_test
{
    public class CheckingAccount : BankAccount
    {
        private double overdraftLimit;

        public CheckingAccount(int accountNumber, Customer customerOwner, double overdraftLimit)
            : base(accountNumber, customerOwner)
        {
            this.overdraftLimit = overdraftLimit;
        }

        public double GetOverdraftLimit()
        {
            return overdraftLimit;
        }

        public void SetOverdraftLimit(double overdraftLimit)
        {
            this.overdraftLimit = overdraftLimit;
        }

        public override void Withdraw(double amount)
        {
            if (balance - amount >= -overdraftLimit)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded");
            }
        }

        public override void PrintBalance()
        {
            Console.WriteLine("Account: " + accountNumber +
                              ", Balance: " + balance +
                              ", Overdraft: " + overdraftLimit);
        }
    }
}
