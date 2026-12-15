using System;

class Question24
{
    static void Main(string[] args)
    {
        CheckEligibiliy(25, 1, 0);
        CheckEligibiliy(12, 1, 0);
        CheckEligibiliy(12, 0, 0);
        CheckEligibiliy(5, 0, 1);
        CheckEligibiliy(25, 1, 1);

    }

    public static void CheckEligibiliy(int A, int C, int D)
    {
        // must be 18+ AND a citizen AND not disqualified.
        // age A, citizen flag C (1 = citizen, 0 = not) and disqualified flag D (1 = disqualified, 0 = not).
        // Not Eligible - Too young, Not a citizen, Disqualified

        string result = "";
        if (A >= 18 && C == 1 && D == 0)
        {
            result = "Eligible";
        }
        else
        {
            result = "Not Eligible - ";
            string temp = "";
            if (A < 18)
                temp = "Too young";
            if (C == 0)
                temp += (temp == "" ? "Not a citizen" : ", Not a citizen");
            if (D == 1)
                temp += (temp == "" ? "Disqualified" : ", Disqualified");

            result += temp;
        }

        Console.WriteLine(result);

    }
}
