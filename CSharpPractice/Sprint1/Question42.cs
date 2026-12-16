using System;

class Question42
{
    static void Main(string[] args)
    {
        RemoveDuplicate("hello");
        RemoveDuplicate("aabbcc");
        RemoveDuplicate("aaAbbcc");
        RemoveDuplicate("zzzz");

    }

    public static void RemoveDuplicate(string str)
    {
        string results = "" + str[0];

        for (int i = 1; i < str.Length; i++)
        {
            if (!results.Contains(str[i]))
            {
                results += str[i];
            }
        }

        Console.WriteLine(results);

    }
}
