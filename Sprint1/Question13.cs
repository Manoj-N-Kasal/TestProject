using System;

class Question13
{
    static void Main(string[] args)
    {
        ArmstrongNum(153);
        ArmstrongNum(0);
        ArmstrongNum(123);
        ArmstrongNum(9474);
    }

    public static void ArmstrongNum(long N)
    {
        if (N < 10)
        {
            Console.WriteLine("Armstrong");
            return;
        }

        long count = 0, temp = N, sum = 0;
        while (N > 0)
        {
            count++;
            N = N / 10;
        }
        //Console.WriteLine($"Count {count} and temp {temp} and temp % 10 {temp % 10}");
        N = temp;
        while (N > 0)
        {
            sum += (long)Math.Pow((N % 10), count) ;
            //Console.WriteLine($"Sum {sum}");
            N /= 10;
        }

        if (temp == sum)
            Console.WriteLine("Armstrong");
        else
            Console.WriteLine("Not Armstrong");

    }
}
