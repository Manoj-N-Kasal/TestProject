using System;

class Question37
{
    static void Main(string[] args)
    {
        CheckPalindromString("Hello");
        CheckPalindromString("A man a plan a canal Panama");
        CheckPalindromString("Madam");
        CheckPalindromString("M");


    }

    public static void CheckPalindromString(string str)
    {
        if (str.Length == 1)
        {
            Console.WriteLine(true);
            return;
        }

        string strlwr = "";
        string reversed = "";
        int i = 0;
        for (; i < str.Length; i++)
        {
            if (str[i] != ' ') strlwr += str[i];
        }

        strlwr = strlwr.ToLower();

        for (i = 0; i < strlwr.Length; i++)
        {
            reversed = strlwr[i] + reversed;
        }

        //Console.WriteLine(strlwr);
        //Console.WriteLine(reversed);
        bool ispalindrom = false;
        if (strlwr == reversed) ispalindrom = true;

        Console.WriteLine(ispalindrom);




    }
}
