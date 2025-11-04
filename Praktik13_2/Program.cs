using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckingAccount acc1 = new CheckingAccount("111", "Ева", 1000, 500);
            acc1.Deposit(200);
            acc1.Withdraw(1500);

            SavingsAccount acc2 = new SavingsAccount("222", "Злата", 2000, 5);
            acc2.Withdraw(2500);

            CreditAccount acc3 = new CreditAccount("333", "Влад", 0, 3000);
            acc3.Withdraw(1000);
        }
    }
}
