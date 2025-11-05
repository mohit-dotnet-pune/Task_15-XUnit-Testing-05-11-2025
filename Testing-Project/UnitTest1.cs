using ArithmeticLib;
using Xunit;

namespace Testing_Project
{
    public class UnitTest1
    {
        private readonly ArithmeticLinb _arithmeticLib;

        
        public UnitTest1()
        {
            _arithmeticLib = new ArithmeticLinb();
        }

        [Fact]
        public void AddTwoSum_Test()
        {
            var result = _arithmeticLib.SumOfTwoNumbers(2, 3);
            Assert.Equal(5, result);
        }

        [Fact]
        public void DivideByZero_Test()
        {
            Assert.Throws<DivideByZeroException>( () => _arithmeticLib.DivisionOfTwoNumbers(2, 0));
        }

        [Theory]
        [InlineData(6,2,3)]
        [InlineData(6,3,2)]
        [InlineData(65,13,5)]
        public void Divide_ValidInputs_ReturnsCorrectResult(int a, int b, double expected)
        {
            var result = _arithmeticLib.DivisionOfTwoNumbers(a, b);
            Assert.Equal(expected, result);
        }
    }
}