namespace Task_03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 3
            static void SumAndSubtract(int num1, int num2, out int sum, out int sub)
            {
                sum = num1 + num2;
                sub = num1 - num2;
            }
            int sum, sub;
            SumAndSubtract(10, 5, out sum, out sub);






            // 5
            static bool IsPrime(int number)
            {
                if (number <= 1)
                    return false;

                for (int i = 2; i <= Math.Sqrt(number); i++)
                {
                    if (number % i == 0)
                        return false;
                }

                return true;
            }








            // 6

            static void MinMaxArray(int[] array, ref int min, ref int max)
            {
                if (array == null || array.Length == 0)
                    return;


                min = array[0];
                max = array[0];

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i] < min)
                        min = array[i];
                    if (array[i] > max)
                        max = array[i];
                }
            }







            // 7
            static int Factorial(int n)
            {
                if (n < 0)
                    return -1;

                int result = 1;
                for (int i = 2; i <= n; i++)
                {
                    result *= i;
                }

                return result;
            }




            // 8. ChangeChar

            static string ChangeChar(string text, int position, char newChar)
            {
                char[] chars = text.ToCharArray();
                chars[position] = newChar;
                return new string(chars);
            }
        }
    }

}
