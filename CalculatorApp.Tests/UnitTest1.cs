using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Fact] // betyder: detta är ett test
        public void Add_TwoPositiveNumbers_ReturnCorrectSum()
        {
            // Arrange - förbered
            var calc = new Calculator();
            int a = 2;
            int b = 3;

            // Act - agera, anropa metoden som ska testas
            int result = calc.Add(a, b);

            // Assert - kontrollera resultatet 
            Assert.Equal(5, result);
        }

        [Fact]
        public void Sub_TwoPositiveNumbers_ReturnCorrectSum()
        {   
            var calc = new Calculator();
            int a = 10;
            int b = 10;

            int result = calc.Sub(a, b);

            Assert.Equal(0, result);
        }

        [Fact]
        public void Multiply_TwoPositiveNumbers_ReturnCorrectRes()
        {
            var calc = new Calculator();
            int a = 5;
            int b = 2;

            int result = calc.Multiply(a, b);

            Assert.Equal(10, result);
        }

        [Fact]
        public void Divide_TwoPositiveNumbers_ReturnCorrectRes()
        {
            var calc = new Calculator();
            int a = 20;
            int b = 10;

            double result = calc.Devide(a, b);

            Assert.Equal(2, result);
        }

        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            var calc = new Calculator();

            Assert.Throws<DivideByZeroException>(() => calc.Devide(10, 0));
        }
    }
}
