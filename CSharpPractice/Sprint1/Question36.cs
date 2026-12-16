using System;

class Question36
{
    static void Main(string[] args)
    {
        ReverseString("Hello");
        ReverseString("ab cd");

    }

    public static void ReverseString(string str)
    {

        string reversed = "";
        for (int i = 0; i < str.Length; i++)
        {
            reversed = str[i] + reversed;

        }

        str = new string([.. str.Reverse()]);

        Console.WriteLine($"Built -in: {str}");
        Console.WriteLine($"Manual: {reversed}");


    }
}
