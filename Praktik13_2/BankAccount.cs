using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_2
{
    abstract class BankAccount
    {
        public string Number;
        public string Owner;
        public decimal Balance;

        public BankAccount(string number, string owner, decimal balance)
        {
            Number = number;
            Owner = owner;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine("Деньги внесены. Новый баланс: " + Balance);
        }
        public abstract void Withdraw(decimal amount);
    }
}
