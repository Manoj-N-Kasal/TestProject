using System;

class Question32
{
    static void Main(string[] args)
    {
        PrintPyramid(3);
        PrintPyramid(5);
        PrintPyramid(10);


    }

    public static void PrintPyramid(int N)
    {
        //Console.WriteLine("_____________---------------_________");
        for (int i = 1; i <= N; i++)
        {
            //for (int j = 1; j <= (2*i + 1); j++)
            //{
            //    // note i row must have (2i-1) stars
            //    // i =1 2-1=> 1 star, i=2 4-1=> 3 star and all remaining space
            //    if (j <= N-i)
            //        Console.Write(" ");
            //    else
            //        Console.Write("*");

            //    //Console.Write("*");

            //}

            for (int j = 1; j < N + i; j++)
            {
                if (j <= N - i)
                    Console.Write(" ");
                else
                    Console.Write("*");

            }
            Console.WriteLine();
        }
    }
}
