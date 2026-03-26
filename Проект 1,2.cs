using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введи свое имя: ");
        string имя = Console.ReadLine();
        Console.WriteLine($"Привет {имя}!");
        Console.Write("Для завершения нажмите любую клавишу...");
        Console.ReadKey();
        Console.Clear();
        Console.Write("Введи свое имя: ");
        string userName = Console.ReadLine();
        Console.WriteLine("Привет {0}!", userName);
        Console.Write("Для завершения нажмите любую клавишу...");
        Console.ReadKey();
        Console.Clear();
        Console.Title = "Работа 1. Проект 2.";
        Console.WindowWidth = 60;
        Console.WindowHeight = 13;
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.Clear();
        Console.SetCursorPosition(15, 6);
        Console.Write("Введи свое имя: ");
        string name = Console.ReadLine();
        Console.WriteLine("Привет {0}!", name);
        Console.Write("\nДля завершения нажмите любую клавишу...");
        Console.ReadKey();
    }
}
