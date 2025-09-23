using System;

class Slovo
{
	public string Text { get; set; }
//чебурек
	public Slovo(string text)
	{
		Text = text;
	}

	public int CountDigits()
	{
		int count = 0;
		foreach (char c in Text)
		{
			if (char.IsDigit(c)) count++;
		}
		return count;
	}
}

class Program
{
	static void Main(string[] args)
	{
		Console.Write("Введіть слово: ");
		string input = Console.ReadLine();
		Slovo slovo = new Slovo(input);
		int digitCount = slovo.CountDigits();
		Console.WriteLine($"Кількість цифр у слові: {digitCount}");
		Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
		Console.ReadKey();
	}
}
