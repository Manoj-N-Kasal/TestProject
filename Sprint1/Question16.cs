using System;

class Question16
{
    static void Main(string[] args)
    {
        Expo(2, 10);
        Expo(5, 0);
        Expo(3, 5);

    }

    public static void Expo(int B, int E)
    {
        // b - 2, e - 10,  and 1024 <- 2^10
        long ans = 1;
        for (int i = 1; i <= E; i++)
        {
            ans *= B;
        }
        Console.WriteLine($"Iterative: {ans}");

        ans = recursiveExpo(B, E);

        Console.WriteLine($"Recursive: {ans}");

    }

    public static long recursiveExpo(int B, int E)
    {
        if (E == 0)
            return 1;

        return  B * recursiveExpo(B, E-1);
    }

}
