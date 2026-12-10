using System;

class Question5
{
    static void Main(string[] args)
    {
        FactorialN(5);
        FactorialN(0);
        FactorialN(20);
        FactorialN(12);
        FactorialN(1);

    }

    public static void FactorialN(int n)
    {
        long prod = 1;
        int i = 1;
        
        for (; i <= n; i++)
        {
            prod = prod * i;
        }

        Console.WriteLine($"{n}! = {prod}");

        // Smallest factor > 1: 5 (Prime)
        i = 2;
        int fact = 1;
        string strTest = "Not Prime";

        while (i < n/2 )
        {
            if (n % i == 0)
            {
                fact = i;
                break;
            }
            i ++;
        }

        if (n < 2)
            strTest = "none";
        else if (fact == 1)
            strTest = "Prime";

        Console.WriteLine($"Smallest factor > 1: {fact} ({strTest})");

    }

}
