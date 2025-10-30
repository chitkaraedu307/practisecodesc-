using DesignPatterns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{
    internal class Program
    {
        static void Main(string[] args)
        {       //Singleton
           // //it shouldnnot allow to create multiple objects
           //var ob = Singleton.GetInstance();
           // ob.MyDbMethod();

            //factory
            Factory ob =new Factory();
            var obj = ob.GetVehical(1);
            obj.showDetails();

            //prototype
            Prototype P = new Prototype();
            P.MName = "Apple";
            P.Price = 100;
            P.Company = "Iphone";
            Prototype p1 =(Prototype)P.Clone();
            Console.WriteLine(P.MName);
            Console.WriteLine(p1.MName);
            p1.MName = "helooo";
            Console.WriteLine("=================");
            Console.WriteLine(P.MName);
            Console.WriteLine(p1.MName);  
            //adapter
            
            IMyInter obj1 = new NewClass();
            obj1.ShowDetails("Happy weekend");

            OlderClass old = new OlderClass();

            IMyInter ab = new Adaptor(old);
            ab.ShowDetails("Happy coding");
            Console.WriteLine("==================");

            //fascade
            //Login o = new Login();
            //o.checkUser();
            //search s = new search();
            //s.searchforproduct();

        
            //cart c = new cart();
            //c.addcart();

            //payment p = new payment();
            //p.paymentdone();
             
            //email e = new email();
            //e.emailsent();

            product p2 = new product();
            p2.buyproduct();

            Console.WriteLine("===============");
            PaymentContext mb = new PaymentContext();

            mb.SetPaymentStrategy(new PayPalPayment());

            mb.Pay(500);

            mb.SetPaymentStrategy(new CreditCardPayment());

            mb.Pay(500);
            Console.WriteLine("======================================");
            ///template
            //JsonProcessor j =new JsonProcessor();
            //j.Connect();
            //j.Read();
            //j.Process();
            //j.Close();
            FileProcessor f = new JsonProcessor();
            f.DoAction();

            FileProcessor r = new XMLProcessor();
            r.DoAction();

            Console.ReadKey();


        }
}
}
