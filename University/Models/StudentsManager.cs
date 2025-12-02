namespace University.Models;

public static class StudentsManager
{
    public static void AddStudents(List<Student> students)
    {
        Console.WriteLine("Adding students");
        int numberOfStudents = InputHelper.ReadInt("Enter the number of students that you want to add: ", 0);
        for (int i = 0; i < numberOfStudents; i++)
        {
            students.Add(new Student());
        }
    }

    public static void ListStudents(List<Student> students)
    {
        if (students.Count == 0)
            throw new ArgumentException("No students found");
        foreach (var student in students)
        {
            Console.WriteLine(student.ToString());
        }
    }
}
