namespace AOC.Y2026
{
    public class Day03 : IProblem
    {
        private string[] forrest = [];

        public void Parse(string[] input)
        {
            forrest = input;
        }

        public object PartOne()
        {
            int squares = 0;

            for (int size = 1; size < forrest[0].Length; size++)
            {
                for (int x = 0; x < forrest[0].Length - size; x++)
                {
                    for (int y = 0; y < forrest.Length - size; y++)
                    {
                        if (forrest[y][x] == '#'
                            && forrest[y + size][x] == '#'
                            && forrest[y][x + size] == '#'
                            && forrest[y + size][x + size] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }

            return squares;
        }

        public object PartTwo()
        {
            int squares = 0;

            for (int size = 1; size < forrest[0].Length; size++)
            {
                for (int x = 0; x < forrest[0].Length - size; x++)
                {
                    for (int y = 0; y < forrest.Length - size; y++)
                    {
                        squares += GetNumSquares(x, y, size);
                    }
                }
            }

            return squares;
        }


        private int GetNumSquares(int x, int y, int size)
        {
            int count = 0;

            for (int i = 0; i < size; i++)
            {
                if (forrest[y][x + i] == '#'
                    && forrest[y + size][x + size - i] == '#'
                    && forrest[y + size - i][x] == '#'
                    && forrest[y + i][x + size] == '#')
                {
                    count++;
                }
            }

            return count;
        }
    }
}