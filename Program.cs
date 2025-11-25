using Test.Models;

namespace Test;

struct Student
{
    public int Id;
    public string Name;
    public string Group;
    public byte Age;


    public void PrintHeader()
    {
        Console.WriteLine("| ID | Name | Age |");
    }

    public void Print()
    {
        Console.WriteLine($"| {Id} | {Name} | {Age} |");
    }
}

class App
{
    public static void Main(string[] args)
    {
        // Console.WriteLine(AppContext.BaseDirectory);

        string filePath = Path.Combine(AppContext.BaseDirectory, "students.csv");
        string[] studentsFromFile = File.ReadAllLines(filePath);

        Student[] students = new Student[studentsFromFile.Length - 1];
        Console.WriteLine(studentsFromFile.Length - 1);
        Console.WriteLine(students.Length);

        for (int i = 0; i < studentsFromFile.Length; i++)
        {
            if (i == 0) continue;

            string line = studentsFromFile[i];
            string[] parts = line.Split(',');

            Student newStudent = new Student();

            newStudent.Id = Int32.Parse(parts[0]);
            newStudent.Name = parts[1];
            newStudent.Group = parts[2];
            newStudent.Age = Byte.Parse(parts[3]);

            students[i - 1] = newStudent;
        }

        foreach (var s in students)
        {
            s.PrintHeader();
            s.Print();
            Console.WriteLine();
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}