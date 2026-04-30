namespace object_oriented_program_test
{
    using System;
    class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer("111", "Shai", "0501111111");
            Customer c2 = new Customer("222", "David", "0522222222");

            CheckingAccount acc1 = new CheckingAccount(1, c1, 500);
            CheckingAccount acc2 = new CheckingAccount(2, c2, 1000);

            acc1.Deposit(1000);
            acc1.Withdraw(1200);

            acc2.Deposit(500, "30/04/2026");
            acc2.Withdraw(200);

            BankBranch branch = new BankBranch(101, "Tel Aviv");

            branch.AddAccount(acc1);
            branch.AddAccount(acc2);

            branch.PrintAccounts();
        }
    }

}
