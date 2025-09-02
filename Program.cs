using System;

namespace BankingSystem
{
    class Account
    {
        // ===== Properties =====
        public double Balance { get; protected set; }
        public string Name { get; set; }

        // ===== Constructor =====
        public Account(double balance, string name)
        {
            Balance = balance;
            Name = name;
        }

        // ===== Methods =====
        public virtual string Deposit(double amount)
        {
            if (amount <= 0)
                return "Deposit Failed: amount must be positive.";

            Balance += amount;
            return "Deposit Successfully!";
        }

        public virtual string Withdraw(double amount)
        {
            if (amount <= 0)
                return "Withdraw Failed: amount must be positive.";

            if (amount > Balance)
                return "Withdraw Failed: insufficient balance.";

            Balance -= amount;
            return "Withdraw Successfully!";
        }

        public virtual string Show_My_Account()
        {
            return $"Hello Mr {Name}, Your Balance = {Balance}";
        }
    }

    class SavingsAccount : Account
    {
        public double InterestRate { get; set; }

        // Constructor
        public SavingsAccount(double balance, string name, double interestRate)
            : base(balance, name)
        {
            InterestRate = interestRate;
        }

        // Override Deposit
        public override string Deposit(double amount)
        {
            if (amount <= 0)
                return "Deposit Failed: amount must be positive.";


            Balance = Balance + amount + ( amount * (InterestRate / 100));

            return $"Deposit Successfully with {InterestRate}% interest!";
        }

        // Override ToString for better display
        public override string Show_My_Account()
        {
            return $"[SavingsAccount: {Name}, Balance: {Balance}, Interest Rate: {InterestRate}%]";
        }
    }

     class TrustAccount : SavingsAccount 
    {
        private int WithdrawCount = 0;
        private const int MaxWithdrawals = 3;
        private const double MaxWithdrawPercent = 0.2;
        public TrustAccount(double balance, string name, double interestRate)
                : base(balance, name, interestRate) { }
        public override string Deposit(double amount)
        {
            if (amount >= 5000)
                Balance += 50; // Bonus

            return base.Deposit(amount); // يحسب الفائدة كمان
        }
        public override string Withdraw(double amount)
        {
            if (WithdrawCount >= MaxWithdrawals)
                return "Withdraw Failed: Max 3 withdrawals allowed per year.";

            if (amount > Balance * MaxWithdrawPercent)
                return $"Withdraw Failed: Cannot withdraw more than 20% of balance.";

            WithdrawCount++;
            return base.Withdraw(amount);
        }
        public override string Show_My_Account()
        {
            return $"[TrustAccount: {Name}, Balance: {Balance}, Interest Rate: {InterestRate}%, Withdrawals Used: {WithdrawCount}/{MaxWithdrawals}]";
        }
    }
    class CheckingAccount : Account
    {
        private const double WithdrawalFee = 1.5;

        // Constructor
        public CheckingAccount(double balance, string name)
            : base(balance, name) { }

        // Override Withdraw
        public override string Withdraw(double amount)
        {
            double total = amount + WithdrawalFee;

            if (amount <= 0)
                return "Withdraw Failed: amount must be positive.";

            if (total > Balance)
                return "Withdraw Failed: insufficient balance (including fee).";

            Balance -= total;
            return $"Withdraw Successfully! Fee of {WithdrawalFee}$ applied.";
        }

        public override string Show_My_Account()
        {
            return $"[CheckingAccount: {Name}, Balance: {Balance}]";
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}
