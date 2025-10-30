using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NnitDemo
{
    internal class lifecycle
    {
        [SetUp]//run this code before test is executed
        public void a()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("setup method is called");
            res.Dispose();
        }
        [TearDown]//run this code after code is executed

        public void b()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("setup method is called");
            res.Dispose();
        }
        [OneTimeSetUp ]//run this code before all the test is executed
        public void c()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("setup method is called");
            res.Dispose();
        }
        [OneTimeTearDown]
        public void d()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("setup method is called");
            res.Dispose();
        }
        [Test]
        public void M1()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("M1 test method called");
            res.Dispose();
            Assert.That(0, Is.EqualTo(0));

        }
        [Test]
        public void M2()
        {
            var res = File.AppendText("C:\\Users\\kapil.x1\\Downloads\\lifecycle.txt");
            res.WriteLine("M2 test method called");
            res.Dispose();
            Assert.That(1, Is.EqualTo(1));

        }

    }
}
