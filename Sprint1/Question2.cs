using System;

class Question2
{
    static void Main(string[] args)
    {
        BasicOperations(10, 5);
    }

    private static void BasicOperations(long A, long B)
    {
        /*
         Sum=13, Diff=7, Product=30, Quotient=3
         Swap with temp: A=3, B=10
         Swap without temp: A=3, B=10
         */

        Console.WriteLine($"Sum={A + B}, Diff={A - B}, Prodcut={A * B}, Quotient={A%B}");

        long temp = A;
        A = B;
        B = temp;

        Console.WriteLine($"Swap with temp: A={A}, B={B}");

        B = A;
        A = temp;

        A = A + B; 
        B = A - B; 
        A = A - B; 

        Console.WriteLine($"Swap without temp: A={A}, B={B}");

    }
}
