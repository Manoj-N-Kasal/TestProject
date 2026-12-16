using System;

class Question29
{
    static void Main(string[] args)
    {
        PrintPatter(4);
        PrintPatter(5);

    }

    public static void PrintPatter(int N)
    {
        /* *
           **
           *** 
           **** N= 4
                         */
        for (int i = 1; i <= N; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }



    }
}
