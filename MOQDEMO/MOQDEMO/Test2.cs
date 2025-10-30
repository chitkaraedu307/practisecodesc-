using MyMathLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using  MyMathLib;


namespace MOQDEMO
{
    internal class Test2
    {

        MyService1 ob = new MyService1();
        [Test]
        public void M1()
        {
            var res = ob.add(10, 20);
            Assert.That(res, Is.EqualTo("the sum is 30"));


        }
        [Test]
        public void M2()
        {
            var res = ob.Multiply(10, 20);
            Assert.That(res, Is.EqualTo("The Multiply is 200"));
        }
    }
}
