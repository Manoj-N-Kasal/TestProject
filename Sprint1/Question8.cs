using System;

class Question8
{
    static void Main(string[] args)
    {
        LCM(4, 6);
        LCM(12, 18);
        LCM(4, 12);
    }


    public static void LCM(long A, long B)
    {
        long LCMValue = (A * B) / GCD(A, B);

        Console.WriteLine(LCMValue);

    }

    public static long GCD(long A, long B)
    {

        if (A == B)
            return A;

        long rem = 1;
        while (rem != 0)
        {
            rem = A % B;
            A = B;
            B = rem;
        }

        return A;
    }
}
