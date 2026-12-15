using System;

class Question21
{
    static void Main(string[] args)
    {
        Calculator(1, "+", 3);
        Calculator(5, "-", 2);
        Calculator(4, "*", 3);

        Calculator(10, "/", 3);
        Calculator(5, "/", 0);

        Calculator(10, "%", 3);
        Calculator(5, "%", 0);

        Calculator(5, "", 0);

    }

    public static void Calculator(int a, string op, int b)
    {
        //  + - * / %
        switch (op)
        {
            case "+":
                Console.WriteLine(a + b);
                break;
            case "-":
                Console.WriteLine(a - b);
                break;
            case "*":
                Console.WriteLine(a * b);
                break;
            case "/":
                if (b == 0)
                    Console.WriteLine("Error: Division by zero");
                else
                    Console.WriteLine((double)a / b);
                break;
            case "%":
                if (b == 0)
                    Console.WriteLine("Error: Division by zero");
                else
                    Console.WriteLine(a % b);
                break;
            default:
                Console.WriteLine("Error: Invalid operator");
                break;
        }

    }
}
