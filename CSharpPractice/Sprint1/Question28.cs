using System;

class Question28
{
    static void Main(string[] args)
    {
        DigitalRoot(9875);
        DigitalRoot(12345);
        DigitalRoot(5);
        DigitalRoot(0);

    }

    public static void DigitalRoot(long N)
    {
        /*
         * Input: N=9875
            Output:
            Loop: 2
            Formula: 2
            Why: 9875 -> 29 -> 11 -> 2. And 9875 mod 9 = 2.
         */

        //string strNum = N.ToString();
        long temp = N, sum = 0;

        while (true)
        {
            while (temp > 0)
            {
                sum = sum + temp % 10;
                temp /= 10;
            }
            if (sum < 10) break;
            else
            {
                temp = sum;
                sum = 0;
            }
        }

        Console.WriteLine($"Loop: {sum}");

        // Formula 
        if (N < 10) Console.WriteLine($"Formula: {N}");
        else
        {
            long rem = N % 9;
            Console.WriteLine($"Formula: {(rem == 0 ? 9 : rem)}");
        }
    }
}
