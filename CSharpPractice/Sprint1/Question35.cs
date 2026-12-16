using System;

class Question35s
{
    static void Main(string[] args)
    {
        StringCount("aeiou");
        StringCount("hello");
        StringCount("hello  ");
        StringCount("rhythm");


    }

    public static void StringCount(string str)
    {
        // Output: Vowels=2, Consonants=3
        int vowels = 0, consonants = 0;
        char ch;
        string strVowels = "aeiou";
        for (int i = 0; i < str.Length; i++)
        {
            ch = str[i];
            if (ch != ' ')
            {
                if (strVowels.Contains(ch)) vowels++;
                else consonants++;
            }
        }

        Console.WriteLine($"Vowels={vowels}, Consonants={consonants}");

    }
}
