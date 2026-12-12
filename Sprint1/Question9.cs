using System;

class Question9
{
    static void Main(string[] args)
    {
        Fib(1);
        Fib(2);
        //Fib(5);
        //Fib(90);

    }

    public static void Fib(int N)
    {
        long a = 0, b = 1, sum;
        //Console.Write(a);
        //Console.Write(" " + b);

        for (int i = 1; i <= N; i++)
        {
            sum = a + b;
            Console.Write(a + " ");

            a = b;
            b = sum;     

        }

    }


}
