
public class Calculator //создаем шаблон который будем копировать в другие переменные через Calculator [] = new Calculator()
{
    public int First; //public - при копировании в переменную будет та же структура:
    public int Second; //2 публика будет структура и функция и функции надо их брать откуда то и их делаем публичными
    public int Calculate()
    {
        return First + Second;
    }
}

class Program //запускается по умолчанию
{
    static void Main() //главная точка входа от которой нельзя через new образовывать благодоря static
    {
        Calculator calc = new Calculator(); //клонируем класс калькулятор
        calc.First = 33; //находим общедоступное First public
        calc.Second = 33;//находим общедоступное Second public
        int result = calc.Calculate(); //запускаем публичнуб функциб Calculate которая берет публичные First и Second и ложим результат ретурна в result
        Console.WriteLine(result);
    }
}
