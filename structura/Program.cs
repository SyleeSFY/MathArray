using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structura
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathArray arr = new double[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"Сумма {arr.Sum()}");
            Console.WriteLine($"Произведение {arr.Product()}");
            Console.WriteLine($"Среднее {arr.Average()}");
            Console.WriteLine($"Минимальное {arr.Min()}");
            Console.WriteLine($"Максимальное {arr.Max()}");
            Console.WriteLine($"Перемножение на число 5: {string.Join(", ", arr.Multiply(5).Array)}");
            Console.WriteLine($"Сумма квадратов {arr.SumOfSquares()}");
        }
    }
}
