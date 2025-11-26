using System;

namespace PracticeWork8.Task1
{
    delegate double Function(double x);

    class Program
    {
        static double Positive(double x) => x * x + 4;
        static double NonPositive(double x) => 0;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введіть число x: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Потрібно було ввести число");
                return;
            }

            if (!double.TryParse(input, out double x))
            {
                Console.WriteLine("Некоректне значення!");
                return;
            }

            // Вибір методу делегатом під час виконання
            Function f;

            if (x > 0)
                f = Positive;
            else
                f = NonPositive;

            double result = f(x);
            Console.WriteLine($"F({x}) = {result}");
        }
    }
}
