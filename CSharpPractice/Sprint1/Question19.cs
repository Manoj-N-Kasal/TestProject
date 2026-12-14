using System;

class Question19
{
    static void Main(string[] args)
    {
        GradeCalculator(99);
        GradeCalculator(90);
        GradeCalculator(80);
        GradeCalculator(65);
        GradeCalculator(52);
        GradeCalculator(45);
        GradeCalculator(-1000);
        GradeCalculator(1000);
    }

    public static void GradeCalculator(int s)
    {
        //90 - 100 = A, 75 - 89 = B, 60 - 74 = C, 50 - 59 = D, below 50 = F.
        string strGrade = "Invalid score";
        if (s >= 90 && s <= 100)
            strGrade = "A";
        else if (s >= 75 && s <= 89)
            strGrade = "B";
        else if (s >= 60 && s <= 74)
            strGrade = "C";
        else if (s >= 50 && s <= 59)
            strGrade = "D";
        else if (s >= 0 && s <= 50)
            strGrade = "F";

        Console.WriteLine(strGrade);
    }
}
