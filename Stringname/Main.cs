namespace Stringname; //один дом одна коробка

class Program
{
    static void Main()
    {
        Stringus person = new Stringus();
        person.name = "Oleg";
        person.age = 13;
        string result = person.SayHello();
        Console.WriteLine(result);
    }
}