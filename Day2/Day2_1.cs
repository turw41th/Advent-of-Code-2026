namespace AdventOfCode2026.Day2
{
	public class Day2_1
	{
		public static string GetResult()
		{
			char[] waypointPattern = "roygbvroygbv".ToCharArray();
			char[] input = File.ReadAllLines("Day2/Day2_Data_TEST.txt")[0].ToCharArray();

			//calculated initial step from stating position 'r' to first waypoint of instruction set.
			int totalDistance = input[0] == waypointPattern[0] ? 6 : waypointPattern.IndexOf(input[0]);
			
			for (int i = 0; i < input.Length - 1; i++)
			{
				int distance = GetWaypointDistance(waypointPattern, input[i], input[i + 1]);
				totalDistance += distance;
			}
			
			return totalDistance.ToString();
		}


		private static int GetWaypointDistance(char[] waypointPattern, char waypoint1, char waypoint2)
		{
			if (waypoint1 == waypoint2)
			{
				return 6;
			}
			
			int wp1Index = waypointPattern.IndexOf(waypoint1);
			char[] wayPointPatternCopy = [.. waypointPattern];

			for (int i = 0; i < wp1Index; i++)
			{
				wayPointPatternCopy[i] = 'x';
			}
			
			int distance = wayPointPatternCopy.IndexOf(waypoint2) - wayPointPatternCopy.IndexOf(waypoint1);
			
			return distance;
		}
	}
}