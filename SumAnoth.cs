

using System.IO.Pipelines;

public class SumUniver
{
    public int Minus(int first, int second)
    {
        return first - second;
    }
}



class Program
{
    static void Main()
    {
        SumUniver minus = new SumUniver();
        int result = minus.Minus(34, 1);
        Console.WriteLine(result);
    }
}
