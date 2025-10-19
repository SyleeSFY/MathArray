using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structura
{
    /// <summary>
    /// Математический массив
    /// Включает в себя возможность:
    /// 1. Вычисление суммы, произведенния массива
    /// 2. Вычисление среднего, минимального, максимального
    /// 3. Перемножение чисел в массиве на число
    /// 4. Сумма квадратов
    /// </summary>
    public struct MathArray
    {
            private double[] _array;

            public double[] Array
            {
                get { return _array; }
            }
            
            /// <summary>
            /// индексация массива
            /// </summary>
            /// <param name="index"></param>
            /// <returns></returns>
            public double this[int index]
            {
                get { return Array[index]; }
                set { Array[index] = value; }
            }

            public MathArray(double[] array)
            {
                _array = array;
            }

            /// <summary>
            /// Преобразователи из double[] в MathArray
            /// и наоборот
            /// </summary>
            /// <param name="array"></param>
            public static implicit operator MathArray(double[] array) => new MathArray(array);

            public static implicit operator double[](MathArray mathArray) => mathArray.Array;

            private bool IsNull(MathArray mathArray) => mathArray.Array == null;

            public double Sum()
            {
                double sum = 0;
                foreach (var item in Array)
                {
                    sum += item;
                }
                return sum;
            }

            public double Product()
            {
                if (IsNull(Array)) return 0;

                double product = 1;
                foreach (var item in Array)
                {
                    product *= item;
                }
                return product;
            }

            public double Average()
            {
                if (IsNull(Array)) return 0;
                return Sum() / Array.Length;
            }

            public double Min()
            {
                if (IsNull(Array)) return 0;

                double min = Array[0];
                for (int i = 1; i < Array.Length; i++)
                {
                    if (Array[i] < min)
                        min = Array[i];
                }
                return min;
            }

            public double Max()
            {
                if (IsNull(Array)) return 0;

                double max = Array[0];
                for (int i = 1; i < Array.Length; i++)
                {
                    if (Array[i] > max)
                        max = Array[i];
                }
                return max;
            }

            public MathArray Multiply(double number)
            {
                if (IsNull(Array)) return new MathArray(null);

                var result = new double[Array.Length];
                for (int i = 0; i < Array.Length; i++)
                {
                    result[i] = Array[i] * number;
                }
                return new MathArray(result);
            }

            public double SumOfSquares()
            {
                if (IsNull(Array)) return 0;

                double sum = 0;
                foreach (var item in Array)
                {
                    sum += item * item;
                }
                return sum;
            }
    }
}
