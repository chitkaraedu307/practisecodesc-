using System.Security.Cryptography.X509Certificates;
using Moq;

namespace MOQDEMO
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void Test1()
        {
            MyService m = new MyService();
            Myclient myclient = new Myclient(m);
            var res = myclient.Display(10, 10);

            Assert.That(res, Is.EqualTo("the sum is 20"));
            //Assert.Pass();
        }
        [Test]
        public void StubTest()
        {
            Stub s = new Stub();
            Myclient myclient = new Myclient(s);
            var res = myclient.Display(10, 20);
            Assert.That(res, Is.EqualTo("the sum is 30"));

        }
        [Test]
        public void fake()
        {
            Fake s = new Fake();
            Myclient myclient = new Myclient(s);
            var res = myclient.Display(10, 20);
            Assert.That(res, Is.EqualTo("the sum is 30"));


        }
        [Test]
        public void MoqTest1()
        {

            //create stub using Moq class
            var ob = new Mock<Imath>();
            ob.Setup(c => c.add(10, 20)).Returns("the sum is 30");

            Fake s = new Fake();
            Myclient myclient = new Myclient(ob.Object);
            var res = myclient.Display(10, 20);
            Assert.That(res, Is.EqualTo("the sum is 30"));
        }
        [Test]
        public void MoqTest2()
        {
            var ob = new Mock<Imath>();
            ob.Setup(c => c.add(It.IsAny<int>(), It.IsAny<int>())).Returns((int a, int b) => $"The Sum is {a + b}");
            Myclient myClient = new Myclient(ob.Object);
            var res = myClient.Display(10, 10);
            Assert.That(res, Is.EqualTo("The Sum is 20"));

        }
        [Test]
        public void  MoqTest3()
        {
            var ob = new Mock<Imath>();
            ob.Setup(c => c.add(It.IsAny<int>(), It.IsAny<int>())).Throws<ArgumentException>();
            Myclient myClient = new Myclient(ob.Object);

            Assert.Throws<ArgumentException>(() => myClient.Display(10, 20));

        }
        [Test]
        public void MoqTest6()
        {
            var ob = new Mock<Imath>();
            ob.Setup(c => c.add(It.IsAny<int>(), It.IsAny<int>())).Returns((int a, int b) => "The Sum is "+(a + b));
            Myclient myClient = new Myclient(ob.Object);
            var res = myClient.Display(10, 20);
            Assert.That(res, Is.EqualTo("The Sum is 30"));
            ob.Verify(c => c.add(10, 20), Times.Once);

        }

        [Test]

        public void MoqTest7()

        {

            var ob = new Mock<Imath>(MockBehavior.Strict);

            ob.Setup(c => c.add(10, 20)).Returns("The sum is 30");

            ob.Setup(c => c.Multiply(10, 20)).Returns("The Multiply is 30");

            Myclient mc = new Myclient(ob.Object);

            var res = mc.Display(10, 20);

            var res1 = mc.DisplayMultiply(10, 20);

            Assert.That(res , Is.EqualTo("The sum is 30"));

        }

        [Test]
        public void MoqTest8()
        {
            var ob = new Mock<Imath>(MockBehavior.Strict);//it will not allow to call the method directly without setup
            ob.Setup(c => c.add(10, 20)).Callback<int, int>((a, b) => Console.WriteLine($"Method Executed Seccessfully {a} {b}")).Returns("The sum is 30");
            Myclient mc = new Myclient(ob.Object);

            var res = mc.Display(10, 20);
            Assert.That(res, Is.EqualTo("The sum is 30"));
        }


        [Test]
        public void MoqTest9()
        {
            var ob = new Mock<Imath>(MockBehavior.Strict);//it will not allow to call the method directly without setup
            ob.SetupProperty(c => c.Data, 10);
            Myclient mc = new Myclient(ob.Object);

            //var res = mc.Display(10, 20);
            Assert.That(ob.Object.Data, Is.EqualTo(10));
        }
        [Test]
        public void MoqTest10()

        {
           
            var ob = new Mock<Imath>();
            bool wasCalled = false;
            //code to register the event
            ob.Object.Myevent += (s, e) => wasCalled = true;
            //code to call the event
            ob.Raise(m => m.Myevent += null, EventArgs.Empty);
            Assert.That(wasCalled, Is.True);
        }
    }
}
