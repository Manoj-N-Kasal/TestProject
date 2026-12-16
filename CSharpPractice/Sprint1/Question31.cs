using System;

class Question31
{
    static void Main(string[] args)
    {
        PrintPattern(4);
        PrintPattern(5);

    }

    public static void PrintPattern(int N)
    {
        int count = 1;
        for (int i = 1; i <= N; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write($"{count++} ");
            }
            Console.WriteLine();
        }



    }
}
