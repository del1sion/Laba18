using System;

class Program
{
    static void Main()
    {
        // ---------- ЗАДАНИЕ 1 ----------
        double[] arr = { -5, 3, -2, 7, -1, 4, 6 };

        Console.WriteLine("Массив:");
        foreach (double x in arr)
            Console.Write(x + " ");
        Console.WriteLine();

        double product = 1;
        foreach (double x in arr)
        {
            if (x < 0)
                product *= x;
        }

        Console.WriteLine("Произведение отрицательных элементов = " + product);

        double max = arr[0];
        int maxIndex = 0;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                maxIndex = i;
            }
        }

        double sum = 0;

        for (int i = 0; i < maxIndex; i++)
        {
            if (arr[i] > 0)
                sum += arr[i];
        }

        Console.WriteLine("Сумма положительных до максимального = " + sum);

        Array.Reverse(arr);

        Console.WriteLine("Массив после переворота:");
        foreach (double x in arr)
            Console.Write(x + " ");

        Console.WriteLine("\n");

        // ---------- ЗАДАНИЕ 2 ----------
        int[,] matrix =
        {
            {1,2,3},
            {4,5,6},
            {7,8,9}
        };

        Console.WriteLine("Двумерный массив:");

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("Элемент второго ряда: " + matrix[1, 2]);
        Console.WriteLine("Любой элемент массива: " + matrix[2, 1]);
    }
}