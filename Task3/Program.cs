using System;

namespace PracticeWork8.Task3
{
    delegate T Operation<T>(T a, T b);

    class Program
    {
        // Методи для int
        static int Add(int a, int b) => a + b;
        static int Sub(int a, int b) => a - b;
        static int Mul(int a, int b) => a * b;
        static int Div(int a, int b) => b == 0 ? 0 : a / b;

        // Методи для double
        static double Add(double a, double b) => a + b;
        static double Sub(double a, double b) => a - b;
        static double Mul(double a, double b) => a * b;
        static double Div(double a, double b) => b == 0 ? 0 : a / b;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Оберіть тип:\n1 — Цілі числа\n2 — Дійсні числа");
            string typeChoice = Console.ReadLine();

            Console.Write("Введіть перше число: ");
            string s1 = Console.ReadLine();

            Console.Write("Введіть друге число: ");
            string s2 = Console.ReadLine();

            Console.Write("Операція (+ - * /): ");
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (typeChoice == "1")
            {
                if (!int.TryParse(s1, out int a) || !int.TryParse(s2, out int b))
                {
                    Console.WriteLine("Некоректні дані!");
                    return;
                }

                Operation<int> del = op switch
                {
                    '+' => Add,
                    '-' => Sub,
                    '*' => Mul,
                    '/' => Div,
                    _ => null
                };

                if (del == null)
                {
                    Console.WriteLine("Невідома операція");
                    return;
                }

                Console.WriteLine($"Результат: {del(a, b)}");
            }
            else if (typeChoice == "2")
            {
                if (!double.TryParse(s1, out double a) || !double.TryParse(s2, out double b))
                {
                    Console.WriteLine("Некоректні дані!");
                    return;
                }

                Operation<double> del = op switch
                {
                    '+' => Add,
                    '-' => Sub,
                    '*' => Mul,
                    '/' => Div,
                    _ => null
                };

                if (del == null)
                {
                    Console.WriteLine("Невідома операція");
                    return;
                }

                Console.WriteLine($"Результат: {del(a, b)}");
            }
            else
            {
                Console.WriteLine("Невідомий тип.");
            }
        }
    }
}
