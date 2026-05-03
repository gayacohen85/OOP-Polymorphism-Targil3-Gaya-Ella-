using System;
using System.Collections.Generic;
using System.Text;

namespace targil2_Gaya_Ella_
{
    internal class Account
    {
        protected int accountNumber;
        protected double balance;

        public Account(int accountNoumber, double balance)
        {
            this.accountNumber = accountNoumber;
            this.balance = balance;   
                
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdraw success. Balance: " + balance);
            }
            else
            {
                Console.WriteLine("Not Enough money");
            }
        }



    }
}
