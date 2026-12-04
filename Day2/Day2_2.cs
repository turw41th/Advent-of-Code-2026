namespace AdventOfCode2026.Day2
{
	public class Day2_2
	{
		public static string GetResult()
		{
			char[] waypointPattern = "roygbv".ToCharArray();
			char[] input = File.ReadAllLines("Day2/Day2_Data.txt")[0].ToCharArray();
			
			Dictionary<char, int> travelDistance = waypointPattern
				.ToDictionary(c => c, c => GetWaypointDistanceNew(0, waypointPattern.IndexOf(c), waypointPattern.Length));
			
			char[] orderedInput = input.OrderByDescending(c => travelDistance[c]).ToArray();

			//calculated initial step from starting position 'r' to first waypoint of instruction set.
			int totalDistance = GetWaypointDistanceNew(0, waypointPattern.IndexOf(orderedInput[0]), waypointPattern.Length);
			
			for (int i = 0; i < orderedInput.Length - 1; i++)
			{
				int distance = GetWaypointDistanceNew(waypointPattern.IndexOf(orderedInput[i]), waypointPattern.IndexOf(orderedInput[i + 1]), waypointPattern.Length);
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