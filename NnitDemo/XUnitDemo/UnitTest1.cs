using System.Collections;

namespace XUnitDemo
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            Assert.Equal(1, 1);
        }
        //[Theory]
        //[InlineData(10, 20, 30)]
        //[MemberData(nameof(Data))]
        [ClassData(typeof(abc))]

        public void Test2(int a, int b, int c)
        {
            Assert.Equal(c, a + b);
        }
        public static IEnumerable<object[]> Data => new List<object[]>
        {
            new object[] { 2, 3, 5 },
            new object[] { 1, 2, 3 }
        };
        class abc:IEnumerable<object[]>
        {

            private static IEnumerable<object[]> Data => new List<object[]>
        {
            new object[] { 2, 3, 5 },
            new object[] { 1, 2, 3 }
        };
            public IEnumerator<object[]> GetEnumerator()
            {
                return Data.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                throw new NotImplementedException();
            }

            

        }
    }
}
