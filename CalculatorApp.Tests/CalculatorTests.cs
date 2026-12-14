namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        // Shared field, available to all tests in this class
        private Calculator calculator;

        // Runs BEFORE EACH test, so every test gets a fresh Calculator
        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();
        }

        // One test, 4 different data sets: (a, b, expected result)
        [TestCase(2, 5, 7)]
        [TestCase(-4, -9, -13)]
        [TestCase(0, 0, 0)]
        [TestCase(-5, 5, 0)]
        public void Add_TwoNumbers_ReturnsSum(int a, int b, int expected)
        {
            // Act
            int result = calculator.Add(a, b);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        // Covers positive, negative and zero values
        [TestCase(3, 4, 12)]
        [TestCase(-2, 5, -10)]
        [TestCase(-3, -3, 9)]
        [TestCase(7, 0, 0)]
        public void Multiply_TwoNumbers_ReturnsProduct(int a, int b, int expected)
        {

            int result = calculator.Multiply(a, b);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Subtract_BiggerMinusSmaller_ReturnsPositive()
        {

            int result = calculator.Subtract(10, 4);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void Divide_TwoNumbers_ReturnsDecimalResult()
        {

            double result = calculator.Divide(7, 2);

            Assert.That(result, Is.EqualTo(3.5));
        }

        // Negative test: dividing by zero MUST throw an exception
        [Test]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {

            // Act + Assert: the lambda is executed by NUnit, which catches the exception
            var exception = Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));

            // Verify the error message as well, not only the exception type
            Assert.That(exception?.Message, Is.EqualTo("Dividing by 0 is not possible!"));
        }

        [TestCase(2, 3, 8)]
        [TestCase(2, 0, 1)]
        [TestCase(5, 1, 5)]
        public void Power_TwoPositive_PositiveResult(int a, int b, int expected)
        {
            int result = calculator.Power(a, b);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1, true)]
        [TestCase(-3, true)]
        [TestCase(501, true)]
        public void IsOdd_OddNumbers_True(int a,bool expected)
        {
            bool result = calculator.IsOdd(a);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(2, false)]
        [TestCase(1024, false)]
        [TestCase(-500, false)]
        public void IsOdd_EvenNumbers_False(int a,bool expected)
        {
            bool result = calculator.IsOdd(a);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}