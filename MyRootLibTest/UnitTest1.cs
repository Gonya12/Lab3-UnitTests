using Xunit;
using MyRootLib;

namespace MyRootLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestSquareRootOf4()
        {
            double a = 4;
            double expected = 2;

            double actual = Root.MyRoot(a);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TestSquareRootOf9()
        {
            double a = 9;
            double expected = 3;

            double actual = Root.MyRoot(a);

            Assert.Equal(expected, actual);
        }
    }
}
