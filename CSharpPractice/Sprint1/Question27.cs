using System;

class Question27
{
    static void Main(string[] args)
    {
        SumofOdd(1, 10);
        SumofOdd(2, 8);
        SumofOdd(5, 5);
        SumofOdd(8, 8);
    }

    public static void SumofOdd(int A, int B)
    {
        long sum = 0;
        int i;
        if (A % 2 == 1) i = A;
        else i = A + 1;

        while (i <= B)
        {
            sum += i;
            i += 2;
        }
        Console.WriteLine(sum);
    }
}
