using System;
using System.Threading;

class Program
{
    static double[] X;
    static double[] Y;

    static double A = 0;
    static double B = 0;

    static object locker = new object();

    static void Main(string[] args)
    {
        int NX = 10;
        int NY = 15;

        X = new double[NX];
        Y = new double[NY];

        Random rnd = new Random();

        // Заповнення вектора X (0..25)
        for (int i = 0; i < NX; i++)
            X[i] = rnd.NextDouble() * 25.0;

        // Заповнення вектора Y (-10..10)
        for (int i = 0; i < NY; i++)
            Y[i] = rnd.NextDouble() * 20.0 - 10.0;

        // Створення потоків
        Thread t0 = new Thread(CalcA);
        t0.Name = "T0";
        t0.Priority = ThreadPriority.Lowest;

        Thread t1 = new Thread(CalcB);
        t1.Name = "T1";
        t1.Priority = ThreadPriority.BelowNormal;

        Console.WriteLine("Початок обчислень...\n");

        t0.Start();
        t1.Start();

        t0.Join();
        t1.Join();

        Console.WriteLine($"\nРезультат A = {A:F6}");
        Console.WriteLine($"Результат B = {B:F6}");

        Console.WriteLine("\nОбчислення завершено.");
        Console.ReadLine();
    }

    static void CalcA()
    {
        double sum = 0;

        foreach (double xi in X)
        {
            double value = Math.Cbrt(xi * Math.Sin(xi * xi));
            sum += value;
        }

        lock (locker)
        {
            A = sum;
        }

        Console.WriteLine($"{Thread.CurrentThread.Name} завершив обчислення A");
    }

    static void CalcB()
    {
        double sum = 0;

        foreach (double yi in Y)
        {
            double value = Math.Cbrt(yi * Math.Cos(yi * yi));
            sum += value;
        }

        lock (locker)
        {
            B = sum;
        }

        Console.WriteLine($"{Thread.CurrentThread.Name} завершив обчислення B");
    }
}

