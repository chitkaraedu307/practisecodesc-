using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MsTestDemo
{
    [TestClass]
    public class DemoTests
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, 1);
        }

        [TestMethod]
        // [DataRow(10, 10, 20)]
        [DynamicData(nameof(Data))]
        // [DataRow(5, 5, 10)]
        public void AddMethod(int x, int y, int z)
        {
            Assert.AreEqual(x + y, z);
        }

        public static IEnumerable<object[]> Data => new List<object[]>
        {
            new object[] { 2, 3, 5 },
            new object[] { 1, 2, 3 }
        };


    }
}