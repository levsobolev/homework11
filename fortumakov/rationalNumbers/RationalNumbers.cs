using fortumakov.Attributes;

namespace fortumakov.rationalNumbers
{
    [DevelopreInfo("Лев Соболев", "2026-11-29")]
    [DevelopreInfo("Лев Соболев", "2026-12-6")]
    public class RationalNumbers
    {
        public int Numerator { get; }
        public int Denominator { get; }

        public RationalNumbers(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public static RationalNumbers operator +(RationalNumbers number1, RationalNumbers number2)
        {
            int denominator = number1.Denominator * number2.Denominator;
            int numerator = number1.Numerator * number2.Denominator + number2.Numerator * number1.Denominator;

            return Reduction(new RationalNumbers(numerator, denominator));
        }

        public static RationalNumbers operator -(RationalNumbers number1, RationalNumbers number2)
        {
            int denominator = number1.Denominator * number2.Denominator;
            int numerator = number1.Numerator * number2.Denominator - number2.Numerator * number1.Denominator;

            return Reduction(new RationalNumbers(numerator, denominator));
        }

        public static bool operator ==(RationalNumbers number1, RationalNumbers number2)
        {
            number1 = Reduction(number1);
            number2 = Reduction(number2);

            int denominator = number1.Denominator * number2.Denominator;
            int numerator1 = number1.Numerator * number2.Denominator;
            int numerator2 = number2.Numerator * number1.Denominator;

            number1 = new RationalNumbers(numerator1, denominator);
            number2 = new RationalNumbers(numerator2, denominator);

            return number1.Numerator == number2.Numerator;
        }

        public static bool operator !=(RationalNumbers number1, RationalNumbers number2)
        {
            return !(number1 == number2);
        }

        public static bool operator >(RationalNumbers number1, RationalNumbers number2)
        {
            if ((number1 - number2) > new RationalNumbers(0, 1)) return true;
            return false;
        }

        public static bool operator <(RationalNumbers number1, RationalNumbers number2)
        {
            if ((number1 - number2) < new RationalNumbers(0, 1)) return true;
            return false;
        }

        public static bool operator >=(RationalNumbers number1, RationalNumbers number2)
        {
            if ((number1 - number2) >= new RationalNumbers(0, 1)) return true;
            return false;
        }

        public static bool operator <=(RationalNumbers number1, RationalNumbers number2)
        {
            if ((number1 - number2) <= new RationalNumbers(0, 1)) return true;
            return false;
        }

        public static RationalNumbers operator --(RationalNumbers number1)
        {
            var number2 = new RationalNumbers(1, 1);

            int denominator = number1.Denominator * number2.Denominator;
            int numerator = number1.Numerator * number2.Denominator - number2.Numerator * number1.Denominator;

            return Reduction(new RationalNumbers(numerator, denominator));
        }

        public static RationalNumbers operator ++(RationalNumbers number1)
        {
            var number2 = new RationalNumbers(1, 1);

            int denominator = number1.Denominator * number2.Denominator;
            int numerator = number1.Numerator * number2.Denominator + number2.Numerator * number1.Denominator;

            return Reduction(new RationalNumbers(numerator, denominator));
        }

        public override bool Equals(object? obj)
        {
            return obj is RationalNumbers number && number == this; 
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public static explicit operator float(RationalNumbers number1)
        {
            return (float)number1.Numerator / number1.Denominator;
        }

        public static explicit operator int(RationalNumbers number1)
        {
            return number1.Numerator / number1.Denominator;
        }

        public static explicit operator RationalNumbers(float number1)
        {
            string numberString = number1.ToString();
            string[] numberstr = numberString.Split('.');
            if(numberstr.Length - 1 == 1)
            {
                int lennumber = numberstr[1].Length;
                int numerator = (int)(number1 * Math.Pow(10, lennumber));
                int denominator = (int)Math.Pow(10, lennumber);

                int ratio = GCD(numerator, denominator);
                numerator /= ratio;
                denominator /= ratio;
                return new RationalNumbers(numerator, denominator);
            }
            return new RationalNumbers((int)number1, 1);
        }

        public static explicit operator RationalNumbers(int number1)
        {
            return new RationalNumbers(number1, 1);
        }

        public static RationalNumbers operator *(RationalNumbers number1, RationalNumbers number2)
        {
            int numerator  = number1.Numerator * number2.Numerator;
            int denominator = number1.Denominator * number2.Denominator;

            int ratio = GCD(numerator, denominator);

            numerator /= ratio;
            denominator /= ratio;

            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator /(RationalNumbers number1, RationalNumbers number2)
        {
            int numerator2 = number2.Denominator;
            int denominator2 = number2.Numerator;

            number2 = new RationalNumbers(numerator2, denominator2);

            return number1 * number2;
        }

        public static RationalNumbers operator %(RationalNumbers number1, RationalNumbers number2)
        {
            var number = number1 / number2;
            int ratio = number.Numerator / number.Denominator;
            int numerator  = number.Numerator - ratio * number.Denominator;
            return new RationalNumbers(numerator, number.Denominator);
        }

        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while(b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public static RationalNumbers Reduction(RationalNumbers number1)
        {
            int ratio = GCD(number1.Denominator, number1.Numerator);
            int numerator = number1.Numerator / ratio;
            int denominator = number1.Denominator / ratio;

            return new RationalNumbers(numerator, denominator);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }
    }
}
