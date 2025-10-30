using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProject
{
    internal class EFAssigment
    {
        moviesdbEntities dc = new moviesdbEntities();
        //public void Q1()
        //{
        //    var res = dc.Orders.Where(t => t.Customer.CustName == "Ravi Kumar").Select(o => new { o.OrderId, o.OrderDate, o.Qty, o.Product.ProductName, o.Product.Price });
        //    foreach (var item in res) {
        //        {
        //            Console.WriteLine($" {item.CustName}, {item.PId}, {item.OrderDate}, {item.Qty}, {item.ProductName}, {item.Price * item.Qty}");
        //        }

        //    }
        public void Q2()
        {
            var res = dc.Customers.Where(c => dc.Orders.Any(o => o.CustId == c.CustId && o.Product.ProductName == "Laptop") && dc.Orders.Any(o => o.CustId == c.CustId && o.Product.ProductName == "Smartphone"));
        }
        public void totalamount()
        {
            var res = dc.Orders.Join(dc.Customers, o => o.CustId, c => c.CustId, (o, c) =>
            new { o.PId, o.OrderDate, o.Qty, c.CustName }).Join(dc.Products, o => o.PId, p => p.PId, (o, p) =>
            new { o.PId, o.OrderDate, o.Qty, o.CustName, p.ProductName, p.Price });
            foreach (var item in res)
            {
                Console.WriteLine($" {item.CustName}, {item.PId}, {item.OrderDate}, {item.Qty}, {item.ProductName}, {item.Price * item.Qty}");

            }
        }
        public void showall()
        {
            foreach (var item in dc.Customers)
            {
                Console.WriteLine(item.CustName);
                foreach (var items in item.Orders)
                {
                    Console.WriteLine(items.OrderId + ":" + items.OrderDate);
                }
            }


        }

    }
}

