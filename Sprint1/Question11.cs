using System;

class Question1
{
	static void Main(string[] args)
	{
		Reverse(12345);
		Reverse(0);
		Reverse(1001);
		Reverse(100);
	}

	public static void Reverse(long N)
	{
		string temp = "0";
		while (N > 0)
		{
			temp += N % 10;
			N = N / 10;
		}

		Console.WriteLine(long.Parse(temp));
	}
}
