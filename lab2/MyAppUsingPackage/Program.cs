using MyNugetLib;

class Program
{
    static void Main()
    {
        var pub = new PublicClass();
        Console.WriteLine(pub.SayHello("Кристина"));

        // var hidden = new InternalClass(); // Ошибка! Недоступен из-за internal
    }
}
