using System;

class Question43
{
    static void Main(string[] args)
    {
        DosomeOP([3, 7, 1, 9, 4]);
        DosomeOP([5]);
        DosomeOP([-3, -1, -7]);
    }

    public static void DosomeOP(int[] arr)
    {
        int max = arr[0], min = arr[0], sum = 0;
        double Avg;

        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
            if (arr[i] > max) max = arr[i];
            if (arr[i] < min) min = arr[i];
        }
        Avg = (double)sum / arr.Length;

        Console.WriteLine($"Max={max}, Min={min}, Sum={sum}, Avg={Avg}");
    }
}
