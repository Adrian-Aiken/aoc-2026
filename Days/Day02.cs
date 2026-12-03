namespace AOC.Y2026
{
    public class Day02 : IProblem
    {
        private string path = "roygbv";
        private string program = string.Empty;
        private Dictionary<char, int> waypoints = new Dictionary<char, int>();

        public void Parse(string[] input)
        {
            program = input[0];
        }

        public object PartOne()
        {
            int dist = 0;

            foreach (var c in program)
            {
                while (path[++dist % 6] != c) ;
            }

            return dist;
        }

        public object PartTwo()
        {
            return program.Count() * 6 - 5;

            // // Previous, very unoptimized solution
            // foreach (var c in path) waypoints[c] = 0;
            // foreach (var c in program) waypoints[c]++;

            // int distance = 0;
            // char current = 'r';

            // while (waypoints.Any(kvp => kvp.Value > 0))
            // {
            //     var (next, hop) = GetFurthest(current);

            //     distance += hop;
            //     distance += (waypoints[next] - 1) * 6;

            //     waypoints[next] = 0;
            //     current = next;
            // }

            // distance += waypoints['r'] * 6;

            // return distance;
        }

        private (char, int) GetFurthest(char current)
        {
            var curPath = path.Rotate(0);
            while (curPath[0] != current)
            {
                curPath = curPath.Rotate(1);
            }

            curPath = curPath.Rotate(1);

            for (int i = 6; i > 0; i--)
            {
                if (waypoints[curPath[i - 1]] > 0)
                {
                    return (curPath[i - 1], i);
                }
            }

            return ('0', -1);
        }
    }
}