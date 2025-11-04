using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_2
{
    internal class SavingsAccount : BankAccount
    {
        public double InterestRate;

        public SavingsAccount(string number, string owner, decimal balance, double rate)
            : base(number, owner, balance)
        {
            InterestRate = rate;
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine("Снято " + amount + ". Баланс: " + Balance);
            }
            else
            {
                Console.WriteLine("Недостаточно средств.");
            }
        }
    }
}
