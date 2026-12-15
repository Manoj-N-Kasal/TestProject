using System;

class Question20
{
    static void Main(string[] args)
    {
        ValidateTraingle(1, 2, 3);
        ValidateTraingle(1, 1, 5);
        ValidateTraingle(3, 2, 1);
        ValidateTraingle(1, 2, 10);
        ValidateTraingle(5, 5, 5);
        ValidateTraingle(5, 3, 5);
        ValidateTraingle(3, 4, 5);
    }

    public static void ValidateTraingle(int a, int b, int c)
    {
        bool isValid = false;
        // (1,1,5), (1 2 10), (3,2,1) --> all are not valid
        //  (5,5,5), (3,3,5)   --> valid once
        if (a == b && a == c)
            isValid = true;
        else if (a + b > c && a + c > b && b + c > a)
            isValid = true;

        if (isValid)
        {
            string type = "";
            if (a == b && a == c)
                type = "Equilateral";
            else if (a == b || a == c || b == c)
                type = "Isosceles";
            else
                type = "Scalene";
            Console.WriteLine("Valid - " + type);
        }
        else
            Console.WriteLine("Not a valid triangle");

    }
}
