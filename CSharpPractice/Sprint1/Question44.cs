using System;

class Question44
{
    static void Main(string[] args)
    {
        RunnersUp([35, 1, 10, 34]);
        RunnersUp([5, 5, 4, 4]);
        RunnersUp([5, 5, 5, 5, 5]);

        RunnersUp([-1, -5, -3, -5]);

    }

    public static void RunnersUp(int[] arr)
    {
        int max = arr[0], secMax = int.MinValue, min = arr[0], secMin = int.MaxValue;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                secMax = max;
                max = arr[i];
            }
            else if (arr[i] < max && arr[i] > secMax)
                secMax = arr[i];

            if (arr[i] < min)
            {
                secMin = min;
                min = arr[i];
            }
            else if (arr[i] > min && arr[i] < secMin)
                secMin = arr[i];

        }
        bool blnFoundSecMax = secMax == int.MinValue ? false : true;
        bool blnFoundSecMin = secMin == int.MaxValue ? false : true;

        string result = $"2nd Largest={(blnFoundSecMax ? secMax.ToString() : "None")}," +
                        $" 2nd Smallest={(blnFoundSecMin ? secMin.ToString() : "None")}";

        Console.WriteLine(result);
    }
}
