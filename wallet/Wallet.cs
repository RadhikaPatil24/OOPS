using System;
namespace wallet
{

    public class Wallet
    {
        // Private balance field
        private int balance;

        // Public read-only property to check current balance
        public int Balance
        {
            get { return balance; }
        }

        // Add money with validation
        public void AddMoney(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Amount to add must be positive.");
                return;
            }

            if (amount > 100000)
            {
                Console.WriteLine("Error: Cannot add more than ₹100,000 at once.");
                return;
            }

            balance += amount;
            Console.WriteLine($"Added ₹{amount}. New balance: ₹{balance}");
        }

        // Make a payment with validation
        public void Pay(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Payment amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine($"Payment of ₹{amount} failed: Insufficient balance (balance is ₹{balance}).");
                return;
            }

            balance -= amount;
            Console.WriteLine($"Payment of ₹{amount} successful. Remaining balance: ₹{balance}");
        }
    }
}
