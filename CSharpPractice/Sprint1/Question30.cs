using System;

class Question30
{
    static void Main(string[] args)
    {

        InvertedPattern(4);
        InvertedPattern(1);

    }

    public static void InvertedPattern(int N)
    {
        for (int i = 1; i <= N; i++)
        {
            for (int j = N; j >= i; j--)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }



    }
}
