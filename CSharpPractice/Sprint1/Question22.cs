using System;

class Question22
{
    static void Main(string[] args)
    {
        Temparature(100, "C");
        Temparature(32, "F");
        Temparature(0, "K");

    }

    public static void Temparature(double T, string scale)
    {
        // F=(C×9/5)+32. K=C+273.15
        double value1, value2;
        switch (scale)
        {
            case "C":
                //F=212.00, K=373.15
                value1 = (T * 9.0 / 5) + 32;
                Console.WriteLine("F= " + value1);
                value2 = T + 273.15;
                Console.WriteLine("F= " + value2);
                break;
            case "F":
                // t=32  C=0.00, K=273.15
                value1 = (T - 32) * 5.0 / 9;
                Console.WriteLine("C= " + value1);
                value2 = value1 + 273.15;
                Console.WriteLine("K= " + value2);
                break;
            case "K":
                // t = 0 C = -273.15, F = -459.67
                value1 = T - 273.15;
                Console.WriteLine("C= " + value1);
                value2 = (value1 * 9.0 / 5) + 32;
                Console.WriteLine("F= " + value2);
                break;
            default:
                break;
        }

    }

}
