namespace megatool;

public class publicthendo
{
    public string name;
    public int age;
    public string Hello()
    {
        return $"Привет {name}, {age}!";
    }
}


public class argsanddo
{
    public string Helo(string name, int age)
    {
        return $"Привет {name}, {age}!";
    }
}

