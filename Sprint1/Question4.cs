using System;

class Question4
{
    static void Main(string[] args)
    {
        SumFirstN(5);
        SumFirstN(10);
        SumFirstN(100);
        SumFirstN(9999);
    }

    public static void SumFirstN(int N)
    {
        long sum = 0;
        int i;

        for (i = 1; i <= N; i++) {
            sum += i;
        }

        Console.WriteLine($"For Loop: {sum}");


        sum = 0;
        i = 1;
        while (i <= N)
        {
            sum += i;
            i++;
        }

        Console.WriteLine($"While Loop: {sum}");

        sum = (N * (N + 1))/2;

        Console.WriteLine($"Formula : {sum}");



    }
}
