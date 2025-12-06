using System.Numerics;
using System.Xml.Serialization;

public static class Program
{
    private static bool IsBetween<T>(this T item, T start, T end)
    {
        return Comparer<T>.Default.Compare(item, start) > 0
            && Comparer<T>.Default.Compare(item, end) < 0;
    }

    public static int Solve1(List<string> battaries)
    {
        int result = 0;
        foreach(var battary in battaries)
        {
            var sorted = battary.Select((ch, idx) => (ch, idx)).OrderByDescending(key => key.ch).ThenBy(key => key.idx).ToList();
            var firstNum = sorted.First(n => n.idx < battary.Length - 1);
            var secondNum = sorted.First(num => num.idx > firstNum.idx);
            result += (int)char.GetNumericValue(firstNum.ch) * 10 + (int)char.GetNumericValue(secondNum.ch);
        }   

        return result;
    }

    public static BigInteger Solve2(List<string> battaries)
    {
        BigInteger result = 0;
        foreach(var battary in battaries)
        {
            var sorted = battary.Select((ch, idx) => (ch, idx)).OrderByDescending(key => key.ch).ThenBy(key => key.idx).ToList();
            int lBorder = -1;
            int len = battary.Length;
            BigInteger curRes = 0;
            for (int i = 11; i >= 0; i--)
            {
                var curNum = sorted.First(num => num.idx.IsBetween(lBorder, len - i));
                lBorder = curNum.idx;
                curRes += new BigInteger(char.GetNumericValue(curNum.ch)) * BigInteger.Pow(10, i);
            }
            result += curRes;
        }   

        return result;
    }

    public static void Main(string[] args)
    {
        var battaries = new List<string>();
        using (var input = File.OpenText("./task/task.txt")) 
        {
            while(!input.EndOfStream)
            {
                battaries.Add(input.ReadLine());
            }    
        }

        Console.WriteLine(Solve1(battaries));
        Console.WriteLine(Solve2(battaries));
    }
}