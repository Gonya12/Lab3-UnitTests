using Xunit;
using MyMaxLib;

namespace MyMaxLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestMax2()
        {
            // arrange
            double a = 10;
            double b = 5;
            double expected = 10;

            // act
            double actual = MaxLib.Max2(a, b);

            // assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TestMax3()
        {
            // arrange
            double a = 10;
            double b = 25;
            double c = 7;
            double expected = 25;

            // act
            double actual = MaxLib.Max3(a, b, c);

            // assert
            Assert.Equal(expected, actual);
        }
    }
}
