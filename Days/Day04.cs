namespace AOC.Y2026
{
    public class Day04 : IProblem
    {
        private string[] barcodes = [];

        public void Parse(string[] input)
        {
            barcodes = input;
        }

        public object PartOne()
        {
            int count = 0;

            foreach (var barcode in barcodes)
            {
                for (int i = 1; i <= barcode.Length; i++)
                {
                    if (IsValidInstructions(barcode, barcode[..i]))
                    {
                        count += i;
                        break;
                    }
                }
            }

            return count;
        }

        public object PartTwo()
        {
            var bigBarcode = string.Join(string.Empty, barcodes);
            for (int i = 1; i <= bigBarcode.Length; i++)
            {
                if (IsValidInstructions(bigBarcode, bigBarcode[..i]))
                {
                    return i;
                }
            }

            return -1;
        }

        // Slow, brute-force method. Good for generating every permutation, not 
        // useful for efficiently solving the problem.
        private IEnumerable<string> GetNextCandidate(string barcode)
        {
            char[] chars = barcode.Distinct().Where(c => c != '?').ToArray();

            if (chars.Length == 0)
            {
                yield return "r";
                yield break;
            }

            if (chars.Length == 1)
            {
                yield return chars[0].ToString();
                yield break;
            }

            var queue = new Queue<string>();
            foreach (var c in chars) queue.Enqueue(c.ToString());

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var c in chars)
                {
                    var next = current + c;
                    queue.Enqueue(next);
                    yield return next;
                }
            }
        }

        private bool IsValidInstructions(string barcode, string instructions)
        {
            char[] test = instructions.ToArray();

            for (int i = 0; i < barcode.Length; i++)
            {
                int mi = i % test.Length;
                if (test[mi] == '?')
                {
                    test[mi] = barcode[i];
                    continue;
                }

                if (barcode[i] != '?' && barcode[i] != test[i % test.Length])
                    return false;
            }

            return true;
        }
    }
}