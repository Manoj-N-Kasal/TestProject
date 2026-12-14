using System;

class Question17
{
    static void Main(string[] args)
    {
        FindLargest3(9, 9, 9);
        FindLargest3(10, 3, 6);
        FindLargest3(3, 10, 5);
        FindLargest3(3, 10, 15);
        FindLargest3(-3, -10, -15);


    }

    public static void FindLargest3(long a, long b, long c)
    {
        if (a == b && a == c)
        {
            Console.WriteLine(a);
            return;
        }
        if (a >= b && a >= c)
            Console.WriteLine(a);
        else if (a <= b && b >= c)
            Console.WriteLine(b);
        else
            Console.WriteLine(c);

    }
}
