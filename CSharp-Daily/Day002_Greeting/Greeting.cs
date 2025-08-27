using System;
class Greeting
{
    static void Main()
    {
        Console.WriteLine("Write your Name:");
        string name = Console.ReadLine();
        Console.WriteLine($"Welcome, {name}!");
    }
}