using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace object_oriented_program_test
{
    public class BankBranch : IBankBranch
    {
        private int branchNumber;
        private string address;
        private CheckingAccount[] accounts;
        private int count;

        public BankBranch(int branchNumber, string address)
        {
            this.branchNumber = branchNumber;
            this.address = address;
            accounts = new CheckingAccount[20];
            count = 0;
        }

        public int GetBranchNumber()
        {
            return branchNumber;
        }

        public string GetAddress()
        {
            return address;
        }

        public void AddAccount(CheckingAccount account)
        {
            if (count < 20)
            {
                accounts[count] = account;
                count++;
            }
            else
            {
                Console.WriteLine("Branch is full");
            }
        }

        public void PrintAccounts()
        {
            Console.WriteLine("Branch: " + branchNumber + " Address: " + address);

            for (int i = 0; i < count; i++)
            {
                accounts[i].GetCustomerOwner().PrintDetails();
                accounts[i].PrintBalance();
                Console.WriteLine("-------------------");
            }
        }
    }
}
