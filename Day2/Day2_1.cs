namespace AdventOfCode2026.Day2
{
	public class Day2_1
	{
		public static string GetResult()
		{
			char[] waypointPattern = "roygbv".ToCharArray();
			char[] input = File.ReadAllLines("Day2/Day2_Data.txt")[0].ToCharArray();

			//calculated initial step from starting position 'r' to first waypoint of instruction set.
			int totalDistance = GetWaypointDistanceNew(0, waypointPattern.IndexOf(input[0]), waypointPattern.Length);
			
			for (int i = 0; i < input.Length - 1; i++)
			{
				int distance = GetWaypointDistanceNew(waypointPattern.IndexOf(input[i]), waypointPattern.IndexOf(input[i + 1]), waypointPattern.Length);
				totalDistance += distance;
			}
			
			return totalDistance.ToString();
		}
		
		private static int GetWaypointDistanceNew(int waypoint1, int waypoint2, int patternLength)
		{
			return ((waypoint2 - waypoint1 - 1 + patternLength) % patternLength) + 1;
		}
	}
}