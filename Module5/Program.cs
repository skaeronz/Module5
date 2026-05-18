using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.WriteLine("ТЕСТ 1 (корректный индекс)");
            int result1 = GetNumberAtIndex(numbers, 2);
            Console.WriteLine($"Результат: {result1}");

            Console.WriteLine("\nТЕСТ 2 (некорректный индекс)");
            int result2 = GetNumberAtIndex(numbers, 10);
            Console.WriteLine($"Результат: {result2}");

            Console.ReadLine();
        }

        static int GetNumberAtIndex(int[] array, int index)
        {
            try
            {
                int value = array[index];
                return value;
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: Индекс находится за пределами массива!");
                return 0;
            }
        }
    }
}
