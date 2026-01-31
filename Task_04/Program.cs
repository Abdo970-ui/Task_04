using System;
using System.Collections.Generic;

namespace BankAccounts.Task_04
{
    // ================= Base Account =================
    public class Account
    {
        public string Name { get; set; }
        public double Balance { get; set; }

        public Account(string name = "Unnamed Account", double balance = 0.0)
        {
            Name = name;
            Balance = balance;
        }

        public virtual bool Deposit(double amount)
        {
            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }

        public virtual bool Withdraw(double amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
    }

    // ================= Savings Account =================
    public class SavingsAccount : Account
    {
        public double InterestRate { get; set; }

        public SavingsAccount(string name = "Unnamed Savings",
                              double balance = 0.0,
                              double interestRate = 0.0)
            : base(name, balance)
        {
            InterestRate = interestRate;
        }

        public override bool Deposit(double amount)
        {
            if (!base.Deposit(amount))
                return false;

            Balance += amount * (InterestRate / 100);
            return true;
        }
    }

    // ================= Checking Account =================
    public class CheckingAccount : Account
    {
        private const double WithdrawFee = 1.50;

        public CheckingAccount(string name = "Unnamed Checking",
                               double balance = 0.0)
            : base(name, balance)
        {
        }

        public override bool Withdraw(double amount)
        {
            return base.Withdraw(amount + WithdrawFee);
        }
    }

    // ================= Trust Account =================
    public class TrustAccount : SavingsAccount
    {
        private const double BonusThreshold = 5000.0;
        private const double BonusAmount = 50.0;

        public TrustAccount(string name = "Unnamed Trust",
                            double balance = 0.0,
                            double interestRate = 0.0)
            : base(name, balance, interestRate)
        {
        }

        public override bool Deposit(double amount)
        {
            if (!base.Deposit(amount))
                return false;

            if (amount >= BonusThreshold)
                Balance += BonusAmount;

            return true;
        }

        public override bool Withdraw(double amount)
        {
            // Max 20% of balance
            if (amount > Balance * 0.2)
                return false;

            return base.Withdraw(amount);
        }
    }

    // ================= Utility Class =================
    public static class AccountUtil
    {
        public static void Deposit(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n=== Depositing ================================");
            foreach (Account acc in accounts)
            {
                if (acc.Deposit(amount))
                    Console.WriteLine($"Deposited {amount} to {acc.Name} (Balance: {acc.Balance})");
                else
                    Console.WriteLine($"Failed Deposit of {amount} to {acc.Name} (Balance: {acc.Balance})");
            }
        }

        public static void Withdraw(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n=== Withdrawing ================================");
            foreach (Account acc in accounts)
            {
                if (acc.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount} from {acc.Name} (Balance: {acc.Balance})");
                else
                    Console.WriteLine($"Failed Withdrawal of {amount} from {acc.Name} (Balance: {acc.Balance})");
            }
        }
    }

    // ================= Program =================
    internal class Program
    {
        static void Main(string[] args)
        {
            // -------- Accounts --------
            List<Account> accounts = new List<Account>
            {
                new Account(),
                new Account("Larry"),
                new Account("Moe", 2000),
                new Account("Curly", 5000)
            };

            AccountUtil.Deposit(accounts, 1000);
            AccountUtil.Withdraw(accounts, 2000);

            // -------- Savings --------
            List<Account> savings = new List<Account>
            {
                
                new SavingsAccount(),
                new SavingsAccount("Superman"),
                new SavingsAccount("Batman", 2000),
                new SavingsAccount("Wonderwoman", 5000, 5.0)
            };

            AccountUtil.Deposit(savings, 1000);
            AccountUtil.Withdraw(savings, 2000);

            // -------- Checking --------
            List<Account> checking = new List<Account>
            {
                new CheckingAccount(),
                new CheckingAccount("Larry2"),
                new CheckingAccount("Moe2", 2000),
                new CheckingAccount("Curly2", 5000)
            };

            AccountUtil.Deposit(checking, 1000);
            AccountUtil.Withdraw(checking, 2000);

            // -------- Trust --------
            List<Account> trust = new List<Account>
            {
                new TrustAccount(),
                new TrustAccount("Superman2"),
                new TrustAccount("Batman2", 2000),
                new TrustAccount("Wonderwoman2", 5000, 5.0)
            };

            AccountUtil.Deposit(trust, 1000);
            AccountUtil.Deposit(trust, 6000);   // Bonus
            AccountUtil.Withdraw(trust, 2000);
            AccountUtil.Withdraw(trust, 3000);  // may fail
            AccountUtil.Withdraw(trust, 500);
        }
    }
}
