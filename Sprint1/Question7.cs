using System;

class Question7
{
    static void Main(string[] args)
    {

        GCD(48, 18);
        GCD(18, 18);
        GCD(7, 13);
        GCD(0, 9);
        GCD(9, 0);
        GCD(1000000000000000000, 999999999999999999);
    }


    public static void GCD(long A, long B)
    {

        if (A == B)
        {
            Console.WriteLine(A);
            return;
        }

        if (A == 0)
        {
            Console.WriteLine(B);
            return;
        }
        else if (B == 0)
        {
            Console.WriteLine(A);
            return;
        }

        long rem = 1;

        while (rem != 0)
        {
            rem = A % B; // 48 % 18 -> 12 --> 18 % 12 -> 6 -> 12 % 6 -> 0 -> 6 % 0
            A = B;
            B = rem;
        }

        Console.WriteLine(A);
    }


}
