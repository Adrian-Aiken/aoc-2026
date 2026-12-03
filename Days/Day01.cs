namespace AOC.Y2026
{
    public class Day01 : IProblem
    {
        private List<int> Ids = new List<int>();

        public void Parse(string[] input)
        {
            Ids.AddRange(input.Select(int.Parse));
        }

        public object PartOne()
        {
            return Ids.GroupBy(s => s)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .Aggregate((a, b) => a * b);
        }

        public object PartTwo()
        {
            return Ids.GroupBy(s => s)
                .OrderByDescending(g => -1 * g.Count())
                .Take(3)
                .Select(g => g.Key)
                .Aggregate((a, b) => a * b);
        }
    }
}