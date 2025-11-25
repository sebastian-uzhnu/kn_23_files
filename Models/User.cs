namespace Test.Models;

public struct User
{
    public void Print()
    {
        string currentDir = Directory.GetCurrentDirectory();
        Console.WriteLine(currentDir);
    }
}