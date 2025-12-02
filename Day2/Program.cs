using System.Numerics;
using System.Text.RegularExpressions;

class Program
{
    private static bool IsValidId(string id)
    {
        if (id.Length % 2 == 1)
            return true;

        return id.Substring(0, id.Length / 2) != id.Substring(id.Length / 2, id.Length / 2);
    }

    private static bool IsValidId2(string id)
    {
        return Regex.Match(id, @"^(\d+)\1+$").Length == 0;
    }

    private static BigInteger SumInvalidRanges(List<string> ranges, Predicate<string> predicate)
    {
        BigInteger result = 0;
        foreach (var range in ranges)
        {
            var iRange = range.Split('-').Select(s => BigInteger.Parse(s)).ToList();
            for (var i = iRange[0]; i <= iRange[1]; i++)
            {
                if (!predicate(i.ToString()))
                    result += i;
            }
        }

        return result;
    }

    public static void Main(string[] args)
    {
        List<string> ranges;
        using (var input = File.OpenText("./task/task.txt"))
        {
            ranges = input.ReadLine()!.Split(',').ToList();
        }
        Console.WriteLine($"The result for the 1st part is {SumInvalidRanges(ranges, IsValidId)}");
        Console.WriteLine($"The result for the 2nd part is {SumInvalidRanges(ranges, IsValidId2)}");
    }
}