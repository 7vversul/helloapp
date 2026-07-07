using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("hello everyone");

        GreetWhite();
        GreetBlack();
    }

    // Метод от разработчика White, который пришел ранее при слиянии
    static void GreetWhite()
    {
        Console.WriteLine("hello white");
    }

    // ДОБАВЬТЕ ЭТОТ НОВЫЙ МЕТОД:
    static void GreetBlack()
    {
        Console.WriteLine("hello black");
    }
     
}
