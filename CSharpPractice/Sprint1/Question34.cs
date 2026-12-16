using System;

class Question34
{
    static void Main(string[] args)
    {
        CheckNum(18);
        CheckNum(19);
        CheckNum(2024);
        CheckNum(2);
        CheckNum(100);


    }

    public static void CheckNum(int N)
    {
        int sum = 0, temp = N;
        while (N > 0)
        {
            sum += N % 10;
            N = N / 10;
        }
        string result = temp % sum == 0 ? "Harshad" : "Not Harshad";
        Console.WriteLine(result);
    }
}
