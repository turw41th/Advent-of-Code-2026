namespace AdventOfCode2026.Day1
{
	public class Day1_1
	{
		public static string GetResult()
		{
			int[] input = File.ReadAllLines("Day1/Day1_Data.txt").Select(int.Parse).ToArray();
			
			var occurrences = new Dictionary<int, int>();

			foreach (int current in input)
			{
				if (occurrences.ContainsKey(current))
				{
					occurrences[current]++;
				}
				else
				{
					occurrences[current] = 1;
				}
			}
			
			occurrences = occurrences.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

			int result = 1;
			
			for (int i = 0; i < 3; i++)
			{
				result = result * occurrences.ElementAt(i).Key;
			}
			
			return result.ToString();
		}
	}
}