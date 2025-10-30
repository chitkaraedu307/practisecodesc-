using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NnitDemo
{
    public class palindrometest
    {
        palindrome p = new palindrome();
        [Test]
        public void stringinit()
        {
            string s = "madam";
            bool res =p.IsPalindrome(s);
            Assert.That(res, Is.True);
        }
        [Test]
        public void stringinotit()
        {
            string s = "hello";
            bool res = p.IsPalindrome(s);
            Assert.That(res, Is.True);
        }
        [Test]
        public void Stringnull()
        {
            string s = " ";
            bool res = p.IsPalindrome(s);
            Assert.That(res, Is.True);
        }


        //bankaccount
       
            

[TestFixture]
    public class BankAccountTests
    {
        BankAccount _account;

        [SetUp]
        public void Setup()
        {
            _account = new BankAccount("Kapil", 1000m);
        }

        [Test]
        public void Deposit_IncreasesBalance()
        {
            _account.Deposit(500m);
            Assert.That(_account.Balance, Is.EqualTo(1500m));
        }

        [Test]
        public void Withdraw_DecreasesBalance()
        {
            _account.Withdraw(300m);
            Assert.That(_account.Balance, Is.EqualTo(700m));
        }

        [Test]
        public void Withdraw_MoreThanBalance_ThrowsException()
        {
            Assert.That(() => _account.Withdraw(2000m), Throws.InvalidOperationException);
            }
        }

        public class DateUtilstests
        {


            DateUtils d = new DateUtils();
            [Test]
            public void displaydate()
            {

                var saturday = new DateTime(2025, 10, 11); // Known Saturday
                Assert.That(d.IsWeekend(saturday), Is.True);

            }
            [Test]
            public void displaydatee()
            {

                var saturday = new DateTime(2025, 12, 11); // Known Saturday
                Assert.That(d.IsWeekend(saturday), Is.True);

            }
        }
       
        public class Mathutiltest
        {

            MathUtils m = new MathUtils();
            [Test]
            public void even()
            {
                var number = 3;
                Assert.That(m.IsEven(number), Is.True);
            }
        }

}
   
}
