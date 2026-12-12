using System;

class Question10
{
    static void Main(string[] args)
    {
        DigitsOp(12345);
        DigitsOp(9);
        DigitsOp(1001);
        DigitsOp(999999999999999999);
    }

    public static void DigitsOp(long N)
    {
        if (N < 10)
        {
            Console.WriteLine($"Count=1, Sum={N}");
            return;
        }
        long count = 0, sum = 0;
        while (N > 0)
        {
            sum += N % 10;
            count++;
            N = N / 10;
        }

        Console.WriteLine($"Count={count}, Sum={sum}");
    }
}
