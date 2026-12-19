namespace megatool;

class Program
{
    static void Main()
    {
        Console.WriteLine($"Выберите режим:\n1. Заполнение public переменных и вызов функции\n2. Сразу вызов функции с аргументами");
        int a = int.Parse(Console.ReadLine());
        string name = "";
        int age = 0;
        string name1 = "";
        int age1 = 0;
        if (a == 1)
        {
            Console.WriteLine("Введите имя: ");
            name = Console.ReadLine();
            Console.WriteLine("Введите возраст: ");
            age = int.Parse(Console.ReadLine());
            publicthendo people = new publicthendo();
            people.name = name;
            people.age = age;
            string result = people.Hello();
            Console.WriteLine(result);
        }
        else if (a == 2)
        {
            Console.WriteLine("Введите имя: ");
            name1 = Console.ReadLine();
            Console.WriteLine("Введите возраст: ");
            age1 = int.Parse(Console.ReadLine());
            argsanddo people1 = new argsanddo();
            string result1 = people1.Helo(name1, age1);
            Console.WriteLine(result1);
        }

    }
}