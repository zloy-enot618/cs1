public class nameyear
{
    public string name;
    public int year;
    public string Hello()
    {
        return $"Здравствуй, {name}. Твой год: {year}!";
    }
}


public class Program
{
    static void Main()
    {
        nameyear strs= new nameyear();
        strs.name = "Олег";
        strs.year = 2013;
        string result = strs.Hello();
        Console.WriteLine(result);
    }
}