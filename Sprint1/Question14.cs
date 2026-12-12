using System;

class Question14
{
	static void Main(string[] args)
	{
		//PerfectNumber(28);
		PerfectNumber(8128);
		//PerfectNumber(1);
		PerfectNumber(12);
	}

	public static void PerfectNumber(long N)
	{
		long sum = 1;
        //     for (int i = 1; i <= N/2; i++)
        //     {
        //if (N % i == 0)
        //{
        //	sum += i;
        //}

        //     }
        for (int i = 2; i * i < N; i++)
        {
			if (N % i == 0)
			{
				//Console.WriteLine($"i {i}  , sum {sum}, N/i  {N/i}");

				sum += i;

				if (i != N/i) 
					sum += N/i;
			}
        }
		//Console.WriteLine($"N {N}  , sum {sum}");

		if (N == sum)
			Console.WriteLine("Perfect");
		else
			Console.WriteLine("Not Perfect");
	}
}
