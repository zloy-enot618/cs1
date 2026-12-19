
public class nameyear
{
    public string Hello(string name, int year)
    {
        return $"Привет {name}, {year}!";
    }
}

class Program
{
    static void Main()
    {
        nameyear hdas = new nameyear();
        string result = hdas.Hello("Oleg", 2013);
        Console.WriteLine(result);
    }
}

