namespace AOC.Y2026
{
    public class Day05 : IProblem
    {
        private List<IButton> Buttons = new List<IButton>();

        public void Parse(string[] input)
        {
            foreach (var button in input[0].Split(' '))
            {
                switch (button[1])
                {
                    case '*': Buttons.Add(new MultButton() { Multiplier = button[2] - '0' }); break;
                    case '/': Buttons.Add(new DivButton() { Divisor = button[2] - '0' }); break;
                    case 'o': Buttons.Add(new OctButton()); break;
                    case 'b': Buttons.Add(new DivButton() { Divisor = 10 }); break;
                    default:
                        if (button[2] == '-')
                        {
                            Buttons.Add(new ReplaceButton() { From = button[1], To = button[4] });
                        }
                        else
                        {
                            Buttons.Add(new DigitButton() { Digit = button[1] - '0' });
                        }
                        break;
                }
            }
        }

        public object PartOne()
        {
            return Utils.Multiset(Buttons, 1)
                .Concat(Utils.Multiset(Buttons, 2))
                .Concat(Utils.Multiset(Buttons, 3))
                .Select(sequence => sequence.Aggregate(0, (digits, button) => button.Press(digits)))
                .Distinct()
                .Sum();
        }

        public object PartTwo()
        {
            var seen = new HashSet<int>();
            var queue = new Queue<int>();
            queue.Enqueue(0);

            while (queue.TryDequeue(out int display))
            {
                foreach (var button in Buttons)
                {
                    var result = button.Press(display);

                    if (result <= 9999 && seen.Add(result))
                    {
                        queue.Enqueue(result);
                    }
                }
            }

            return seen.Sum();
        }
    }

    interface IButton
    {
        public bool CanPressFirst() => false;
        public int Press(int value);
    }

    class DigitButton : IButton
    {
        public int Digit { get; set; }
        public bool CanPressFirst() => true;
        public int Press(int value) => (value * 10) + Digit;
    }

    class MultButton : IButton
    {
        public int Multiplier { get; set; }
        public int Press(int value) => value * Multiplier;
    }

    class DivButton : IButton
    {
        public int Divisor { get; set; }
        public int Press(int value) => value / Divisor;
    }

    class ReplaceButton : IButton
    {
        public char From { get; set; }
        public char To { get; set; }
        public bool CanPressFirst() => From == '0';
        public int Press(int value) => int.Parse(value.ToString("D1").Replace(From, To));
    }

    class OctButton : IButton
    {
        public int Press(int value) => int.Parse(Convert.ToString(value, 8));
    }
}