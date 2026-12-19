namespace HelloFunction;


class Program
{
    static void Main()
    {
        HelloSay hellofunction = new HelloSay();
        string result = hellofunction.SaysHello("Oleg", 2013);
        Console.WriteLine(result);
    }
}
