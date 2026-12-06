using System.Diagnostics;
using System.Drawing;

namespace AOC.Y2026
{
    public class Day06 : IProblem
    {
        private Dictionary<int, List<int>> WireMap = new Dictionary<int, List<int>>();

        public void Parse(string[] input)
        {
            foreach (var line in input)
            {
                var parts = line.Split('-');
                int from = int.Parse(parts[0]);

                foreach (var to in parts[1].Split(',').Select(int.Parse))
                {
                    if (!WireMap.ContainsKey(from)) WireMap[from] = new List<int>();
                    if (!WireMap.ContainsKey(to)) WireMap[to] = new List<int>();

                    WireMap[from].Add(to);
                    WireMap[to].Add(from);
                }
            }
        }

        public object PartOne()
        {
            var map = WireMap.ToDictionary(p => p.Key, p => p.Value.ToList());

            while (map.Count > 1)
            {
                var toRemove = map.Where(kvp => kvp.Value.Count < 4).ToArray();
                foreach (var (light, wires) in toRemove)
                {
                    foreach (var wire in wires)
                    {
                        map[wire].Remove(light);
                    }

                    map.Remove(light);
                }
            }

            return map.First().Key;
        }

        /// NOTE: DOES NOT GARUNTEE SINGLE CORRECT ANSWER
        ///     It may return instead a set of points that are possibly the answer
        public object PartTwo()
        {
            // Example input
            //var p1 = FindCoordsOfDistance(7, 1, new Point(11, 20));
            //var p2 = FindCoordsOfDistance(7, 2, new Point(10, 22));
            //var p3 = FindCoordsOfDistance(7, 3, new Point(12, 20));

            // Real input
            var p1 = FindCoordsOfDistance(2026, 1, new Point(47, 30));
            var p2 = FindCoordsOfDistance(2026, 2, new Point(29, 59));
            var p3 = FindCoordsOfDistance(2026, 3, new Point(56, 35));

            var p = p1.Intersect(p2).Intersect(p3);

            return string.Join(" | ", p.Select(p => $"{p.X},{p.Y}"));
        }

        private List<Point> FindCoordsOfDistance(int target, int startId, Point origin)
        {
            int distance = FindDistToLight(target, startId);
            var toReturn = new List<Point>();

            for (int dx = 0; dx <= distance; dx++)
            {
                int dy = distance - dx;
                toReturn.Add(new Point(origin.X + dx, origin.Y + dy));
                toReturn.Add(new Point(origin.X + dx, origin.Y - dy));
                toReturn.Add(new Point(origin.X - dx, origin.Y + dy));
                toReturn.Add(new Point(origin.X - dx, origin.Y - dy));
            }

            return toReturn.Distinct().ToList();
        }

        private int FindDistToLight(int target, int startId)
        {
            var seen = new HashSet<int>();
            var queue = new Queue<(int, int)>();
            queue.Enqueue((startId, 0));

            while (queue.TryDequeue(out (int id, int dist) check))
            {
                if (check.id == target) return check.dist;
                if (seen.Add(check.id))
                {
                    foreach (var wire in WireMap[check.id])
                    {
                        queue.Enqueue((wire, check.dist + 1));
                    }
                }
            }

            throw new UnreachableException();
        }
    }
}