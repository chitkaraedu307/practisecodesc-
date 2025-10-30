using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NnitDemo
{
    class palindrome
    {

        public bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            var reversed = new string(input.Reverse().ToArray());
            return input.Equals(reversed, StringComparison.OrdinalIgnoreCase);
        }


        
    }
    class BankAccount
    {
        public string Owner { get; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal initialBalance)
        {
            Owner = owner;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount) => Balance += amount;

        public void Withdraw(decimal amount)
        {
            if (amount > Balance) throw new InvalidOperationException("Insufficient funds");
            Balance -= amount;
        }
    }
       class DateUtils
        {
            public bool IsWeekend(DateTime date)
            {
                return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek ==
                DayOfWeek.Sunday;
            }
        }

    public class MathUtils
    {
        public bool IsEven(int number) => number % 2 == 0;
    }

}
