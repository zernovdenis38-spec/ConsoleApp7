namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Задание 1 ---");
            int start = GetValidInt("Введите начало диапазона: ");
            int end = GetValidInt("Введите конец диапазона: ");

            PrintSquaresTable(start, end);
            Console.WriteLine();

            Console.WriteLine("--- Задание 2 ---");
            int number = GetValidInt("Введите число: ");

            string isPositive = IsPositive(number) ? "Да" : "Нет";
            string isEven = IsEven(number) ? "Да" : "Нет";
            int square = GetSquare(number);
            int cube = GetCube(number);

            Console.WriteLine($"Число положительное: {isPositive}");
            Console.WriteLine($"Число чётное: {isEven}");
            Console.WriteLine($"Квадрат числа = {square}");
            Console.WriteLine($"Куб числа = {cube}");
            Console.WriteLine();

            Console.WriteLine("--- Задание 3 ---");
            int size = GetValidInt("Введите размер массивов: ");

            int[] array1 = CreateAndFillArray(size);
            int[] array2 = CreateAndFillArray(size);

            Console.Write("Первый массив: ");
            PrintArray(array1);

            Console.Write("Второй массив: ");
            PrintArray(array2);

            int sum1 = GetArraySum(array1);
            int sum2 = GetArraySum(array2);

            Console.WriteLine($"Сумма первого массива = {sum1}");
            Console.WriteLine($"Сумма второго массива = {sum2}");

            CompareSums(sum1, sum2);
        }

        static int GetValidInt(string prompt)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out result))
                {
                    return result;
                }
                Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");
            }
        }

        static void PrintSquaresTable(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                int sq = i * i;
                Console.WriteLine($"Число: {i}, квадрат: {sq}");
            }
        }

        static bool IsPositive(int n)
        {
            return n > 0;
        }

        static bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        static int GetSquare(int n)
        {
            return n * n;
        }

        static int GetCube(int n)
        {
            return n * n * n;
        }

        static int[] CreateAndFillArray(int size)
        {
            Random rand = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(1, 101);
            }
            return arr;
        }

        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }

        static int GetArraySum(int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }

        static void CompareSums(int sum1, int sum2)
        {
            if (sum1 > sum2)
            {
                Console.WriteLine("Сумма первого массива больше.");
            }
            else if (sum2 > sum1)
            {
                Console.WriteLine("Сумма второго массива больше.");
            }
            else
            {
                Console.WriteLine("Суммы равны.");
            }
        }
    }
}
