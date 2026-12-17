using System;

class Question41
{
    static void Main(string[] args)
    {
        //RunLengthEncoding("AAABBBCCDDDD");
        //RunLengthEncoding("AAABBBCCDDDDE");
        RunLengthEncoding("ABBBCDDDDE");
        RunLengthEncoding("AAAAAAAAAA");
        RunLengthEncoding("ABCD");



    }

    public static void RunLengthEncoding(string str)
    {
        //Input: S='AAABBBCCDDDD'
        //Output: A3B3C2D4
        int count = 1;
        char ch = str[0];
        string result = "";

        for (int i = 1; i < str.Length; i++)
        {
            if (ch == str[i])
            {
                count++;
            }
            else
            {
                result += ch + "" + (count > 1 ? count : "");

                ch = str[i];
                count = 1;
            }
        }
        result += ch + "" + (count > 1 ? count : "");

        Console.WriteLine(result);
    }
}
