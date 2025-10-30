namespace NnitDemo
{
    public class Tests
    {
        //unit testing happens
        //i want to test add method
        [Test]//include method for testing
        [TestCaseSource(nameof(GetDataFromCsv))]
        
        public void AddTest(int a,int b,int c)
        {
            //1.Arrange : keeping all variables and object ready
            MyMath ob = new MyMath();
            //int a = 10;
            //int b = 20;
            //2.Act : keep the output ready
            int ec = ob.Add(a, b);
            
            //3.Assert : comparing output with expected
            Assert.That(c, Is.EqualTo(ec));

        }

        [Test]
        [Category("Math")]
        //[Ignore("incomplete Logic")]
        public void DivideTest()
        {
            //1.Arrange : keeping all variables and object ready
            MyMath ob = new MyMath();
            int a = 5;
            int b = 0;
            //2.Act : keep the output ready
            //int c = ob.Divide(a, b);

            //3.Assert : comparing output with expected
            //Assert.That(c, Is.EqualTo(10));
          var res =  Assert.Throws<DivideByZeroException>(() => ob.Divide(a, b));
            Assert.That(res.Message, Is.EqualTo("u r trying to divide by zero"));

        }
        [Test]
        public void MultiplyTest()
        {
            //1.Arrange : keeping all variables and object ready
            MyMath ob = new MyMath();
            int a = 10;
            int b = 2;
            ////2.Act : keep the output ready
            int c = ob.Multiply(a, b);

            //3.Assert : comparing output with expected
            Assert.That(c, Is.EqualTo(20));



        }
        //create multiple test data like this
        public static IEnumerable<TestCaseData> MyTestData()
        {
            yield return new TestCaseData(10, 20, 30);
            yield return new TestCaseData(-10, -5, -15);
            yield return new TestCaseData(10, -5, 5);
            yield return new TestCaseData(-5, 10, 5);
        }

        static IEnumerable<object[]> GetDataFromCsv()
        {
            foreach (var line in File.ReadAllLines("C:\\Users\\kapil.x1\\Downloads\\filename.csv"))
            {
                var parts = line.Split(',');
                yield return new object[]
                {
                    int.Parse(parts[0]),
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                };
            }
        }


    }
}

