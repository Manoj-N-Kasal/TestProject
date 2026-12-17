using System;

class Question18
{
    static void Main(string[] args)
    {
        CheckLeapYear(2024);
        CheckLeapYear(1900);
        CheckLeapYear(2000);
        CheckLeapYear(2023);
        CheckLeapYear(2400);
        CheckLeapYear(2100);
    }

    public static void CheckLeapYear(int year)
    {
        bool isLeapYear = false;
        if (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0))
            isLeapYear = true;

        Console.WriteLine($"{(isLeapYear ? "Leap Year" : "Not a Leap Year")}");
    }
}
