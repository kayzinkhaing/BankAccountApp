using System;

namespace BankAccountApp
{
    public class BankAccount
    {
        public string Owner { get; protected set; }
        public Guid AccountNumber { get; private set; }
        public decimal Balance { get; protected set; }

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }

        // Display name for grid (Owner + optional InterestRate)
        public virtual string DisplayName => Owner;

        // Deposit method
        public virtual string Deposit(decimal amount)
        {
            if (amount <= 0)
                return "Error: Deposit amount must be greater than zero.";

            Balance += amount;
            return $"Success: Deposited {amount} to {Owner}. Current balance: {Balance}.";
        }

        // Withdraw method
        public virtual string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return "Error: Withdraw amount must be greater than zero.";

            if (Balance < amount)
                return "Error: Insufficient balance.";

            Balance -= amount;
            return $"Success: Withdrawn {amount} from {Owner}. Current balance: {Balance}.";
        }
    }
}