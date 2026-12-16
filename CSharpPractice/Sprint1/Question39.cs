using System;

class Question39
{
    static void Main(string[] args)
    {
        CheckWordFrequency("to be or not to be", "be");
        CheckWordFrequency("Apple apple APPLE", "apple");
        CheckWordFrequency("to be or not to be", "BE");

    }

    public static void CheckWordFrequency(string str, string W)
    {
        string[] words = str.Split(' ');
        int count = 0;
        for (int i = 0; i < words.Length; i++)
        {
            if (W.Equals(words[i], StringComparison.OrdinalIgnoreCase))
                count++;
        }

        Console.WriteLine(count);

    }
}
