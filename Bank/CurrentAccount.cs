using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class CurrentAccount: IBankAccount
    {
        private const Double minimumBalance = 5000;
        private Double Balance;

        public void Deposit(Double ammount)
        {
            if (ammount > 0)
            {
                Balance += ammount;
            }
            else
            {
                Console.WriteLine("Invalid ammount");
            }


        }
        public void Withdraw(double amount)
        {
            if (Balance - amount < minimumBalance)
            {
                Console.WriteLine($"Withdrawal denied. Minimum balance required: \u20B9{minimumBalance}.");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawal successful. Balance: \u20B9{Balance}");
            }
        }
        

        public Double CheckBalance()
        {
            return Balance;
        }
    }
}
