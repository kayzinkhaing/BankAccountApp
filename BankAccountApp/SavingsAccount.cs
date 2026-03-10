using System;

namespace BankAccountApp
{
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; private set; }

        public SavingsAccount(string owner, decimal interestRate)
            : base(owner)
        {
            InterestRate = interestRate;
        }

        // Display name includes interest
        public override string DisplayName => $"{Owner} ({InterestRate}%)";

        public override string Deposit(decimal amount)
        {
            if (amount <= 0)
                return "Error: Deposit amount must be greater than zero.";

            decimal interest = amount * InterestRate / 100;
            Balance += amount + interest;
            return $"Success: Deposited {amount} + Interest {interest} ({InterestRate}%). Current balance: {Balance}.";
        }
    }
}