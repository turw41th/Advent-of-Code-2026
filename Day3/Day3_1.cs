namespace AdventOfCode2026.Day3
{
	public class Day3_1
	{
		public static string GetResult()
		{
			List<string> input = File.ReadLines("Day3/Day3_Data.txt").ToList();
			
			
			char[,] grid = new char[input.Count, input.First().Length];
			
			for (int i = 0; i < input.Count; i++)
			{
				for (int j = 0; j < input[i].Length; j++)
				{
					grid[i, j] = input[i][j];
				}
			}
			
			//List<(int, int)> hashs = 
			
			
			return "Hello, World!";
		}
	}
}