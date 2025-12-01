
namespace NguyenChiHuy_2131200104_Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World!");
            //long result = AddTwoNumber(5, 8);
            //Console.WriteLine(result);
            //SwapNumbers(5, 8);
            //ClassifyStudent(80);
            //PrintMonthInfo(11);
            //Console.WriteLine(SumToN(5));

            int userInput;
            do
            {
                Console.WriteLine("Please select your method that you want to use!");
                Console.WriteLine($"1. Add 2 numbers\n2. SwapNumbers\n3. Classify Student\n4. PrintMonthInfo\n5. Sum to N\n0. Exit");
                Console.WriteLine($"Please enter your chose: ");

                userInput = int.Parse(Console.ReadLine());

                switch (userInput)
                {
                    case 1:
                        Console.Write("Enter first number: ");
                        long a = long.Parse(Console.ReadLine());
                        Console.Write("Enter second number: ");
                        long b = long.Parse(Console.ReadLine());
                        long result = AddTwoNumber(a, b);
                        Console.WriteLine($"Result = {result}");
                        break;

                    case 2:
                        Console.Write("Enter first number: ");
                        int x = int.Parse(Console.ReadLine());
                        Console.Write("Enter second number: ");
                        int y = int.Parse(Console.ReadLine());
                        SwapNumbers(x, y);
                        break;

                    case 3:
                        Console.Write("Enter student score: ");
                        double score = double.Parse(Console.ReadLine());
                        ClassifyStudent(score);
                        break;

                    case 4:
                        Console.Write("Enter month (1-12): ");
                        int month = int.Parse(Console.ReadLine());
                        PrintMonthInfo(month);
                        break;

                    case 5:
                        Console.Write("Enter n: ");
                        int n = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Sum from 1 to {n} = {SumToN(n)}");
                        break;

                    case 0:
                        Console.WriteLine("Exiting program... Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please choose from 0 to 5.");
                        break;
                }

            } while (userInput != 0);


        }

        static long SumToN(int n)
        {
            if (n <= 0)
            {
                return 0;
            }
            long result = 0;
            for (int i = 1; i <= n; i++)
            {
                result += i;
            }
            return result;
        }

        static long AddTwoNumber(long a, long b)
        {
            return a + b;
        }

        static void SwapNumbers(int numberA, int numberB)
        {
            Console.WriteLine($"Number A is: {numberA} and number B is: {numberB}");
            int temp = numberB;
            numberB = numberA;
            numberA = temp;
            Console.WriteLine($"After swap, number A is: {numberA} and number B is: {numberB}");
        }

        static void ClassifyStudent(double averageScore)
        {
            if (averageScore >= 90)
            {
                Console.WriteLine("Excellent");
            }
            else if (averageScore >= 80)
            {
                Console.WriteLine("Good");
            }
            else if (averageScore >= 70)
            {
                Console.WriteLine("Fair");
            }
            else
            {
                Console.WriteLine("Average");
            }
        }

        static void PrintMonthInfo(int month)
        {
            if (month < 0 || month > 12)
            {
                Console.WriteLine("Input is not valid!");
                return;
            }

            switch (month)
            {
                case 1:
                    Console.WriteLine("January - Has 31 days");
                    break;
                case 2:
                    Console.WriteLine("February - Has 28 or 29 days");
                    break;
                case 3:
                    Console.WriteLine("March - Has 31 days");
                    break;
                case 4:
                    Console.WriteLine("April - Has 30 days");
                    break;
                case 5:
                    Console.WriteLine("May - Has 31 days");
                    break;
                case 6:
                    Console.WriteLine("June - Has 30 days");
                    break;
                case 7:
                    Console.WriteLine("July - Has 31 days");
                    break;
                case 8:
                    Console.WriteLine("August - Has 31 days");
                    break;
                case 9:
                    Console.WriteLine("September - Has 30 days");
                    break;
                case 10:
                    Console.WriteLine("October - Has 31 days");
                    break;
                case 11:
                    Console.WriteLine("November - Has 30 days");
                    break;
                case 12:
                    Console.WriteLine("December - Has 31 days");
                    break;
            }


        }
    }
}
