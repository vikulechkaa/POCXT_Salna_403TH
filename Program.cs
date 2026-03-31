using System;
using System.Diagnostics;
using System.Threading;

namespace DistributedSystems_Var19
{
    class Program
    {
        static int N;
        static double[,] MA, MB, MC;
        static double a, b, g;
        static Barrier barrier;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Програма обчислення MA = a * (b * MB + g * MC) ===");
            
            Console.Write("Введіть розмірність матриць N (наприклад, 1000): ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out N)) N = 1000;

            MA = new double[N, N];
            MB = new double[N, N];
            MC = new double[N, N];

            int P = Environment.ProcessorCount;
            barrier = new Barrier(P);

            Console.WriteLine($"Система виявила {P} ядер. Запуск {P} обчислювальних потоків...");

            Thread[] threads = new Thread[P];
            for (int i = 0; i < P; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() => Worker(threadId, P));
                threads[i].Start();
            }

            foreach (var t in threads) t.Join();

            Console.WriteLine("\n[УСПІХ] Усі обчислення завершено.");
            if (N <= 5) PrintResult();
            
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }

        static void Worker(int id, int P)
        {
            if (id == 0)
            {
                Console.WriteLine("Потік 0: Генерація даних...");
                a = 1.25; 
                FillMatrix(MB); 
                b = 2.1; g = 0.85;
                FillMatrix(MC);
                Console.WriteLine("Дані готові. Починаємо паралельний розрахунок...");
            }

            barrier.SignalAndWait();

            int startRow = id * (N / P);
            int endRow = (id == P - 1) ? N : (id + 1) * (N / P);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = startRow; i < endRow; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    MA[i, j] = a * (b * MB[i, j] + g * MC[i, j]);
                }
            }
            sw.Stop();
            Console.WriteLine($"Потік {id}: рядки {startRow}..{endRow-1} за {sw.ElapsedMilliseconds} мс.");

            barrier.SignalAndWait();
        }

        static void FillMatrix(double[,] matrix)
        {
            Random rnd = new Random();
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    matrix[i, j] = rnd.NextDouble() * 10;
        }

        static void PrintResult()
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                    Console.Write($"{MA[i, j]:F2} ");
                Console.WriteLine();
            }
        }
    }
}