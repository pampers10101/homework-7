using System;
using PLINQ;
using ParallelCalculations;

class Program
{
    static void Main()
    {
        Console.WriteLine("Параллельные вычисления:\n");
        Console.WriteLine("1. Факториалы:");
        var factorialCalc = new FactCalc();
        int[] factorialInputs = { 0, 1, 4, 5, 6 };

        try
        {
            var factorials = factorialCalc.Compute(factorialInputs);
            foreach (var kvp in factorials)
            {
                Console.WriteLine($"  {kvp.Key}! = {kvp.Value}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("2. Числа Фибоначчи:");
        var fibCalc = new FibCalc();
        int[] fibIndices = { 0, 1, 5, 10, 15 };

        try
        {
            var fibNumbers = fibCalc.Compute(fibIndices);
            foreach (var kvp in fibNumbers)
            {
                Console.WriteLine($"  F({kvp.Key}) = {kvp.Value}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
   

        Console.WriteLine("\nPLINQ:");

        var evenCounter = new ChetCalc();
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 321, 22, 14, 14 };
        int evenCount = evenCounter.Count(numbers);
        Console.WriteLine($"Чётных чисел: {evenCount}");

        var primeFinder = new ProstCalc();
        int[] primes = primeFinder.Find(1, 100);
        Console.WriteLine($"Простые числа (1–100): {string.Join(", ", primes)}");

        var sumSquares = new SquaCalc();
        long sum = sumSquares.Calculate(new int[] { 1, 2, 3, 4, 5 });
        Console.WriteLine($"Сумма квадратов: {sum}");
    }
}
