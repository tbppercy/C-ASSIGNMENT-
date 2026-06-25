using System;

class Student
{
    public string Name { get; set; } = "";
    public string StudentId { get; set; } = "";
    public string Programme { get; set; } = "";
    public string Level { get; set; } = "";

    public int CSharp { get; set; }
    public int Database { get; set; }
    public int Networks { get; set; }
    public int WebDevelopment { get; set; }
    public int Mathematics { get; set; }

    public int Total
    {
        get
        {
            return CSharp + Database + Networks + WebDevelopment + Mathematics;
        }
    }

    public double Average
    {
        get
        {
            return Total / 5.0;
        }
    }

    public string Grade
    {
        get
        {
            if (Average >= 80) return "A";
            if (Average >= 70) return "B";
            if (Average >= 60) return "C";
            if (Average >= 50) return "D";
            return "F";
        }
    }

    public string Status
    {
        get
        {
            return Average >= 50 ? "Passed" : "Failed";
        }
    }
}

class Program
{
    static Student[] students = new Student[3];

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    EnterResults();
                    break;

                case 2:
                    ViewReport();
                    break;

                case 3:
                    Console.WriteLine("Thank you for using the Student Results Processing System.");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

        } while (choice != 3);
    }

    static void EnterResults()
    {
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\nEnter Details for Student {i + 1}");

            Student student = new Student();

            Console.Write("Enter Full Name: ");
            student.Name = Console.ReadLine() ?? "";

            Console.Write("Enter Student ID: ");
            student.StudentId = Console.ReadLine() ?? "";

            Console.Write("Enter Programme: ");
            student.Programme = Console.ReadLine() ?? "";

            Console.Write("Enter Level: ");
            student.Level = Console.ReadLine() ?? "";

            student.CSharp = GetScore("Programming with C#");
            student.Database = GetScore("Database Systems");
            student.Networks = GetScore("Computer Networks");
            student.WebDevelopment = GetScore("Web Development");
            student.Mathematics = GetScore("Mathematics for Computing");

            students[i] = student;
        }

        Console.WriteLine("\nStudent records saved successfully.");
    }

    static void ViewReport()
    {
        bool hasData = false;

        foreach (Student? student in students)
        {
            if (student == null)
                continue;

            hasData = true;

            Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");

            Console.WriteLine($"Student Name: {student.Name}");
            Console.WriteLine($"Student ID: {student.StudentId}");
            Console.WriteLine($"Programme: {student.Programme}");
            Console.WriteLine($"Level: {student.Level}");

            Console.WriteLine($"\nProgramming with C#: {student.CSharp}");
            Console.WriteLine($"Database Systems: {student.Database}");
            Console.WriteLine($"Computer Networks: {student.Networks}");
            Console.WriteLine($"Web Development: {student.WebDevelopment}");
            Console.WriteLine($"Mathematics for Computing: {student.Mathematics}");

            Console.WriteLine($"\nTotal Score: {student.Total}");
            Console.WriteLine($"Average Score: {student.Average:F1}");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine($"Status: {student.Status}");

            Console.WriteLine("--------------------------------------");
        }

        if (!hasData)
        {
            Console.WriteLine("Please enter student results first.");
        }
    }

    static int GetScore(string course)
    {
        int score;

        do
        {
            Console.Write($"Enter score for {course}: ");

            while (!int.TryParse(Console.ReadLine(), out score))
            {
                Console.Write("Invalid input. Enter a number: ");
            }

            if (score < 0 || score > 100)
            {
                Console.WriteLine("Invalid score. Score must be between 0 and 100.");
            }

        } while (score < 0 || score > 100);

        return score;
    }
}