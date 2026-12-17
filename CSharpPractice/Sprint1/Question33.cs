using System;

class Question33
{
    static void Main(string[] args)
    {
        //PrintPattern33(3, 5);

        //PrintPattern33(2, 4);
        //PrintPattern33(4, 1);

        //PrintPattern33(1, 4);

        PrintPattern33(5, 10);

    }

    public static void PrintPattern33(int M, int N)
    {
        for (int i = 1; i <= M; i++)
        {
            for (int j = 1; j <= N; j++)
            {
                if (i == 1 || i == M)
                    Console.Write("*");
                else if (j == 1 || j == N)
                    Console.Write("*");
                else
                    Console.Write(" ");

            }
            Console.WriteLine();
        }
    }
}
