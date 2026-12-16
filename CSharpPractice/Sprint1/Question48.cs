using System;

class Question48
{
    static void Main(string[] args)
    {
        FindAllPrime([2, 3, 4, 5, 6, 7, 8, 9, 10]);
        FindAllPrime([-7, 0, 1, 2, 2]);
    }

    public static void FindAllPrime(int[] arr)
    {
        // Input: arr=[2,3,4,5,6,7,8,9,10]
        //Output: Primes = [2, 3, 5, 7], Sum = 17
        string result = "";
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (CheckPrime(arr[i]))
            {
                sum += arr[i];
                if (result.Length > 0) result += ", ";
                result += arr[i];
            }
        }

        Console.WriteLine($"[{result}], Sum = {sum}");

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
