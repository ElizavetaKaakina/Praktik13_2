using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_2
{
    internal class CreditAccount : BankAccount
    {
        public decimal CreditLimit;

        public CreditAccount(string number, string owner, decimal balance, decimal limit)
            : base(number, owner, balance)
        {
            CreditLimit = limit;
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance + CreditLimit >= amount)
            {
                Balance -= amount;
                Console.WriteLine("Снято " + amount + ". Баланс: " + Balance);
            }
            else
            {
                Console.WriteLine("Превышен кредитный лимит.");
            }
        }
    }
}
