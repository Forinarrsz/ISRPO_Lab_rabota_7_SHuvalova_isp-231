using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class BankAccount
    {

        private decimal Balance = 0;

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Пополнение: {amount}. Баланс: {Balance}");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                this.Balance -= amount;
                Console.WriteLine($"Снятие: {amount}. Баланс {Balance}");
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
            }
        }

    }
}
