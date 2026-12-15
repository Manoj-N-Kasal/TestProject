using System;

class Question25
{
    static void Main(string[] args)
    {
        Tables(10);
        Tables(0);
        Tables(-5);

    }

    public static void Tables(int n)
    {
        for (int i = 1; i <= 10; i++)
        {
            // 1 x 1 = 1
            Console.WriteLine($"{n} X {i} = {n * i}");
        }
    }
}
