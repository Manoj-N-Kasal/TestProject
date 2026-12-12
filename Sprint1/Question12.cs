using System;


class Question12
{
    static void Main(string[] args)
    {
        CheckPalindrome(121);
        CheckPalindrome(0);
        CheckPalindrome(12321);
        CheckPalindrome(12300);

    }

    public static void CheckPalindrome(long N)
    {
        if (N % 10 == 0)
        {
            Console.WriteLine("Not Palindrome");
            return;
        }
        long temp = Reverse(N);

        if (temp == N)
            Console.WriteLine("Palindrome");
        else
            Console.WriteLine("Not Palindrome");

    }

    public static long Reverse(long N)
    {
        string temp = "0";
        while (N > 0)
        {
            temp += N % 10;
            N = N / 10;
        }
        return long.Parse(temp);
    }
}
