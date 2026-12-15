using System;


class Question26
{
    static void Main(string[] args)
    {
        //CheckPrimeInRange(10, 30); // 11 13 17 19 23 29

        CheckPrimeInRange(2, 2);
        //CheckPrimeInRange(1, 1);

        //CheckPrimeInRange(14, 16);

        //CheckPrimeInRange(1, 20);


    }

    public static void CheckPrimeInRange(int A, int B)
    {
        string result = "";

        for (int i = A; i <= B; i++)
        {
            result += CheckPrime(i) ? $"{i} " : "";
        }
        result = result != "" ? result : "None";
        Console.WriteLine(result);
    }

    public static bool CheckPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        int i = 3;
        while (i * i <= n)
        {
            if (n % i == 0)
            {
                return false;
            }
            i += 2;
        }

        return true;

    }
}
