using System;

class Question6
{
    static void Main(string[] args)
    {
        checkPrime(0);
        checkPrime(1);
        checkPrime(2);
        checkPrime(7);
        checkPrime(12);
        checkPrime(49);
    }


    public static void checkPrime(long n)
    {
        bool isPrime = true;

        // 0,1 not prime, anything divided by 2 also not prime
        if (n <= 1 || n % 2 == 0)
        {
            isPrime = false;
        }

        // just check if n is divisible by any other numbers
        if (isPrime)
        {
            int i = 3;
            while (i*i <= n)
            {
                if (n % i == 0)
                {
                    isPrime = false;
                    break;
                }
                i+=2;
            }
        }

        Console.WriteLine(isPrime ? "Prime": "Not Prime");

    }

}
