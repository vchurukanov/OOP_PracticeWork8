using System;

namespace PracticeWork8.Task2
{
    delegate void MonthInfo();

    class Program
    {
        static string[] months =
        {
            "Січень", "Лютий", "Березень",
            "Квітень", "Травень", "Червень",
            "Липень", "Серпень", "Вересень",
            "Жовтень", "Листопад", "Грудень"
        };

        static double[] avgTemp =
        {
            -5.3, -3.0, 2.0,
            10.5, 16.0, 20.3,
            22.0, 21.5, 15.0,
            8.0, 3.0, -1.5
        };

        // 3 довільні місяці
        static void ShowJanuary()
        {
            Console.WriteLine($"{months[0]} — {avgTemp[0]}°C");
        }

        static void ShowMay()
        {
            Console.WriteLine($"{months[4]} — {avgTemp[4]}°C");
        }

        static void ShowOctober()
        {
            Console.WriteLine($"{months[9]} — {avgTemp[9]}°C");
        }


        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть номер місяця (1-12): ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int m) || m < 1 || m > 12)
            {
                Console.WriteLine("Некоректний номер місяця!");
                return;
            }

            Console.WriteLine($"Місяць: {months[m - 1]}");
            Console.WriteLine($"Середня температура: {avgTemp[m - 1]}°C");
            Console.WriteLine();

            // Групове перетворення методів
            MonthInfo info = ShowJanuary;
            info += ShowMay;
            info += ShowOctober;

            Console.WriteLine("Приклад роботи делегата з груповим перетворенням:");
            info();
        }
    }
}
