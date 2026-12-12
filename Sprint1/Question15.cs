using System;

class Question15
{
	static void Main(string[] args)
	{
		FindAllDivisors(12);
		FindAllDivisors(36);
		FindAllDivisors(7);
		FindAllDivisors(1);

	}

	public static void FindAllDivisors(long N)
	{
		if (N == 1)
		{
			Console.Write("1");
			return;
		}
		string lastDivs = "";
        for (int i = 1; i * i <= N; i++)
        {
			if (N % i == 0)
			{
				Console.Write(i + " ");
				lastDivs = N / i + " "+ lastDivs;
			}

        }
		Console.Write(lastDivs);
		Console.WriteLine();
    }
}
