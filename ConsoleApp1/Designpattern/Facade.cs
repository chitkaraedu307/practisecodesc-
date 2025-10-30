using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{

    internal class Login
    {
        public void checkUser()
        {
            Console.WriteLine("login with the valid credentials");
        }
    }
    internal class search
    {
        public void searchforproduct()
        {
            Console.WriteLine("search for product");
        }
    }
    internal class cart
    {
        public void addcart()
        {
            Console.WriteLine("add to cart");
        }
    }
    internal class payment
    {
        public void paymentdone()
        {
            Console.WriteLine("payment logic");
        }

    }
    internal class email
    {
        public void emailsent()
        {
            Console.WriteLine("send email logic goes here");
        }

    }

    class product
    {
        Login l;
        search s;
        cart c;
        payment pay;
        email email;

        public product()
        {
            l = new Login();
            s = new search();
            c = new cart();
            pay = new payment();
            email = new email();

        }
        public void buyproduct()
        {
            l.checkUser();
            s.searchforproduct();
            c.addcart();
            pay.paymentdone();
            email.emailsent();
        }
    }
        internal class Facade
        {


        }
    
}
