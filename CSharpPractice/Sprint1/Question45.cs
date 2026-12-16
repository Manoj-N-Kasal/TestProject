using System;

class Question45
{
    static void Main(string[] args)
    {
        ReverseArray([1, 2, 3, 4, 5]);
        ReverseArray([2]);
    }

    public static void ReverseArray(int[] arr)
    {
        //[1,2,3,4,5] -> [5,4,3,2,1] 
        int i = 0, j = arr.Length - 1, temp;
        while (i < j)
        {
            temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;

            i++;
            j--;
        }
        Console.WriteLine(string.Join(", ", arr));
    }
}
