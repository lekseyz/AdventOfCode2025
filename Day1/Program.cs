using System.Reflection.Emit;

class Program
{
    public static int Part1Solve(string filename)
    {
        var curPos = 50;
        var nextPosCount = (int diff) => ((curPos + diff) % 100 + 100) % 100; 
        var pass = 0;
        using (var input = File.OpenText(filename))
        {
            while (!input.EndOfStream)
            {
                int t = input.Read();
                int n = int.Parse(input.ReadLine() ?? "0");
                if ('L' == (char)t) curPos = nextPosCount(-n);
                else if ('R' == (char)t) curPos = nextPosCount(n);
                else Console.WriteLine($"Expected R or L rotate type, but got {(char)t}");

                if (curPos == 0) pass++;
            }
        }

        return pass;
    }

    public static int Part2Solve(string filename)
    {
        var curPos = 50;
        var nextPosCount = (int diff) =>
        {
            var pass = 0;
            if (diff < 0)
            {
                pass = curPos > 0 && Math.Abs(diff) >= Math.Abs(curPos) ? 1 : 0;
            }
            pass += Math.Abs(curPos + diff) / 100;
            var newPos = ((curPos + diff) % 100 + 100) % 100;

            return (newPos, pass);
        };
        var pass = 0;
        using (var input = File.OpenText(filename))
        {
            while(!input.EndOfStream) {
                int t = input.Read();
                int n = int.Parse(input.ReadLine() ?? "0");
                Tuple<int, int> res;
                if ('L' == (char)t) res = nextPosCount(-n).ToTuple();
                else if ('R' == (char)t) res = nextPosCount(n).ToTuple();
                else { Console.WriteLine($"Expected R or L rotate type, but got {(char)t}"); return -1; }

                curPos = res.Item1;
                pass += res.Item2;
            }
        }

        return pass;
    }

    public static void Main(string[] args)
    {
        Console.WriteLine($"The result for 1st part is {Part1Solve("./task/task.txt")}");
        Console.WriteLine($"The result for 2nd part is {Part2Solve("./task/task.txt")}");
    }
}