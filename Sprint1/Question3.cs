using System;

class Question3
{
    static void Main(string[] args)
    {
        CheckEvenorOdd(4);
        CheckEvenorOdd(7);
        CheckEvenorOdd(0);
        CheckEvenorOdd(-7);
    }

    public static void CheckEvenorOdd(int N)
    {
        if (N % 2 == 0)
            Console.WriteLine("Even");
        else
            Console.WriteLine("Odd");
    }
}