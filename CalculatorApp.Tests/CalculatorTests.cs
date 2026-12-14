using CalculatorApp;

namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculatorTests
    {

        [Test]
        public void Add_TwoPositiveNumbers()
        {
            var calculator = new Calculator();

            int result = calculator.Add(2, 5);

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void Add_TwoNegativeNumbers()
        {
            var calculator = new Calculator();

            int result = calculator.Add(-4, -9);

            Assert.That(result, Is.EqualTo(-13));
        }

        [Test]
        public void Subtract_BiggerMinusSmaller_ReturnsPositive()
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            int result = calculator.Subtract(10, 4);

            // Assert
            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void Divide_TwoNumbers_ReturnsDecimalResult()
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            double result = calculator.Divide(7, 2);

            // Assert
            Assert.That(result, Is.EqualTo(3.5));
        }
    }
}