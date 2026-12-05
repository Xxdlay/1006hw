using System;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.Write("Enter number (1..100): ");
            int number = int.Parse(Console.ReadLine());

            if (number < 1 || number > 100)
            {
                Console.WriteLine("Error: number must be from 1 to 100");
            }
            else
            {
                if (number % 3 == 0 && number % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (number % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (number % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(number);
                }
            }

            Console.WriteLine("==========");

            // Task 2
            Console.Write("Enter value: ");
            double value = double.Parse(Console.ReadLine());

            Console.Write("Enter percent: ");
            double percent = double.Parse(Console.ReadLine());

            double result2 = value * percent / 100;
            Console.WriteLine($"Result: {result2}");

            Console.WriteLine("==========");

            // Task 3
            Console.Write("Enter digit 1: ");
            int d1 = int.Parse(Console.ReadLine());

            Console.Write("Enter digit 2: ");
            int d2 = int.Parse(Console.ReadLine());

            Console.Write("Enter digit 3: ");
            int d3 = int.Parse(Console.ReadLine());

            Console.Write("Enter digit 4: ");
            int d4 = int.Parse(Console.ReadLine());

            int result3 = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
            Console.WriteLine(result3);

            Console.WriteLine("==========");

            // Task 4
            Console.Write("Enter 6-digit number: ");
            string input4 = Console.ReadLine();

            if (input4.Length != 6 || !int.TryParse(input4, out int num4))
            {
                Console.WriteLine("Error: not a 6-digit number");
            }
            else
            {
                Console.Write("Enter first position (1..6): ");
                int pos1 = int.Parse(Console.ReadLine());

                Console.Write("Enter second position (1..6): ");
                int pos2 = int.Parse(Console.ReadLine());

                if (pos1 < 1 || pos1 > 6 || pos2 < 1 || pos2 > 6)
                {
                    Console.WriteLine("Error: invalid position");
                }
                else
                {
                    char[] digits = new char[6];
                    for (int i = 0; i < 6; i++)
                    {
                        digits[i] = input4[i];
                    }

                    char temp4 = digits[pos1 - 1];
                    digits[pos1 - 1] = digits[pos2 - 1];
                    digits[pos2 - 1] = temp4;

                    string result4 = "";
                    foreach (char c in digits)
                    {
                        result4 += c;
                    }

                    Console.WriteLine(result4);
                }
            }

            Console.WriteLine("==========");

            // Task 5
            Console.Write("Enter date (dd.mm.yyyy): ");
            string input5 = Console.ReadLine();
            DateTime date = DateTime.Parse(input5);

            string season = "";
            int month = date.Month;

            if (month == 12 || month == 1 || month == 2)
            {
                season = "Winter";
            }
            else if (month >= 3 && month <= 5)
            {
                season = "Spring";
            }
            else if (month >= 6 && month <= 8)
            {
                season = "Summer";
            }
            else
            {
                season = "Autumn";
            }

            Console.WriteLine($"{season} {date.DayOfWeek}");

            Console.WriteLine("==========");

            // Task 6
            Console.Write("Enter temperature: ");
            double temp6 = double.Parse(Console.ReadLine());

            Console.WriteLine("1 - Fahrenheit to Celsius");
            Console.WriteLine("2 - Celsius to Fahrenheit");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                double c = (temp6 - 32) * 5 / 9;
                Console.WriteLine($"Celsius: {c}");
            }
            else if (choice == 2)
            {
                double f = temp6 * 9 / 5 + 32;
                Console.WriteLine($"Fahrenheit: {f}");
            }
            else
            {
                Console.WriteLine("Wrong choice");
            }

            Console.WriteLine("==========");

            // Task 7
            Console.Write("Enter first number: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int end = int.Parse(Console.ReadLine());

            if (start > end)
            {
                int temp7 = start;
                start = end;
                end = temp7;
            }

            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }

            Console.WriteLine("==========");

            // Task 8
            Console.Write("Enter number: ");
            string str8 = Console.ReadLine();
            int number8 = int.Parse(str8);
            int power = str8.Length;

            int sum8 = 0;
            for (int i = 0; i < str8.Length; i++)
            {
                int digit = int.Parse(str8[i].ToString());
                sum8 += (int)Math.Pow(digit, power);
            }

            if (sum8 == number8)
            {
                Console.WriteLine("Armstrong number");
            }
            else
            {
                Console.WriteLine("Not Armstrong number");
            }

            Console.WriteLine("==========");

            // Task 9
            Console.Write("Enter number: ");
            int number9 = int.Parse(Console.ReadLine());

            int sum9 = 0;
            for (int i = 1; i < number9; i++)
            {
                if (number9 % i == 0)
                {
                    sum9 += i;
                }
            }

            if (sum9 == number9 && number9 > 0)
            {
                Console.WriteLine("Perfect number");
            }
            else
            {
                Console.WriteLine("Not perfect number");
            }
        }
    }
}