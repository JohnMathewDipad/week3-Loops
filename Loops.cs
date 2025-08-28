using System;

class LoopExercises
{
    static void Main()
    {
        CountDown();
        PrintOddNumbers();
        PowerOfNumber(3, 4); 
        SumOfSquares();
        SumOfOddDigits(987654321);
    }
    // 1. Count Down from 10 to 1
    static void CountDown()
    {
        Console.WriteLine("Countdown from 10 to 1:");
        for (int i = 10; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine("\n");
    }
    // 2. Print Odd Numbers between 1 and 50
    static void PrintOddNumbers()
    {
        Console.WriteLine("Odd numbers from 1 to 50:");
        int num = 1;
        while (num <= 50)
        {
            if (num % 2 != 0)
                Console.Write(num + " ");
            num++;
        }
        Console.WriteLine("\n");
    }
    // 3. Power of a Number (base^exponent)
    static void PowerOfNumber(int baseNum, int exponent)
    {
        Console.WriteLine($"Power of {baseNum}^{exponent}:");
        int result = 1, count = 0;

        do
        {
            result *= baseNum;
            count++;
        } while (count < exponent);

        Console.WriteLine($"Result = {result}\n");
    }
    // 4. Sum of Squares of first 10 numbers
    static void SumOfSquares()
    {
        Console.WriteLine("Sum of squares of first 10 natural numbers:");
        int sum = 0;
        for (int i = 1; i <= 10; i++)
        {
            sum += i * i;
        }
        Console.WriteLine($"Sum of Squares = {sum}\n");
    }
    // 5. Sum of Odd Digits in a given number
    static void SumOfOddDigits(int number)
    {
        Console.WriteLine($"Sum of odd digits in {number}:");
        int sum = 0;
        while (number > 0)
        {
            int digit = number % 10;
            if (digit % 2 != 0)
                sum += digit;
            number /= 10;
        }
        Console.WriteLine($"Sum of Odd Digits = {sum}\n");
    }
}
