namespace CalculatorApp
{
    public class Calculator
    {
        public int Add(int x, int y)
         { 
            return x + y; 
        }

        public int Subtract(int x,int y)
        { 
            return x - y; 
        }

        public double Divide(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("Dividing by 0 is not possible!");
            }
            return (double) x / y;
        }

        public int Multiply(int x, int y)
        {
            return x * y;
        }

        /// <summary>
        /// REQUIREMENT: Returns baseNumber raised to the power of exponent.
        /// The exponent is always 0 or greater.
        /// Examples: Power(2, 3) = 8, Power(5, 1) = 5
        /// </summary>
        public int Power(int baseNumber, int exponent)
        {
            // Any number raised to the power of 0 is 1, so start from 1
            int result = 1;

            // Multiply by baseNumber exactly "exponent" times
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNumber;
            }

            return result;
        }

        /// <summary>
        /// REQUIREMENT: Returns true if the number is odd, otherwise false.
        /// Works for ALL integers.
        /// Examples: IsOdd(3) = true, IsOdd(4) = false
        /// </summary>
        public bool IsOdd(int number)
        {
            // "!= 0" also works for negatives, because in C# -3 % 2 is -1, not 1
            return number % 2 != 0;
        }

    }
}
