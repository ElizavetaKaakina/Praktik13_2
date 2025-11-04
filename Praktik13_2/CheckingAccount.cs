using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_2
{
    internal class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit;

        public CheckingAccount(string number, string owner, decimal balance, decimal overdraft)
            : base(number, owner, balance)
        {
            OverdraftLimit = overdraft;
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance + OverdraftLimit >= amount)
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
