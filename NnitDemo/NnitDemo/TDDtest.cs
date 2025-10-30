using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using mylib;
namespace NnitDemo
{
    internal class TDDtest
    {
        TDDdemo ob = new TDDdemo();
        Class1 c1= new Class1();
        Class2 c2=new Class2();
        [Test]
        public void TestAdd()
        {
            int c = c1.AddMethod(10, 20);
            Assert.That(30,Is.EqualTo(c));
        }
        [Test]
        public void Divide()
        {
            int c = c2.DivdeMethod(20, 10);
            Assert.That(2, Is.EqualTo(c));
        }
    }
}
