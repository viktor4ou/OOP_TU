using University.Models;

List<Student> students = new();

bool exit = false;
int group;
while (!exit)
{
    Console.WriteLine();
    Console.WriteLine("===== Student MANAGEMENT MENU =====");
    Console.WriteLine("1. Add students");
    Console.WriteLine("2. List all students");
    Console.WriteLine("3. Get min and max grade by group");
    Console.WriteLine("4. Get average groups grade");
    Console.WriteLine("5. Save and Exit");
    Console.WriteLine("====================================");

    Console.Write("Choose option (1-4): ");
    string choice = Console.ReadLine();

    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
                StudentsManager.AddStudents(students);
                break;

            case "2":
                StudentsManager.ListStudents(students);
                break;

            case "3":
                group = InputHelper.ReadInt("Enter group number: ", 0);
                var results = GroupManager.GetMinMaxAverageGradeForGroup(students, group);
                Console.WriteLine($"Min grade: {results.min} Max grade: {results.max}");
                break;

            case "4":
                var groupAverages = GroupManager.GetAverageGradeForAllGroups(students);

                foreach (var kvp in groupAverages)
                {
                    Console.WriteLine($"Group {kvp.Key}: {kvp.Value:F2}");
                }
                break;
            case "5":
                StudentsRepository.SaveToFile(students);
                Console.WriteLine("Data saved to students.txt. Exiting...");
                exit = true;
                break;

            default:
                Console.WriteLine("Invalid option. Please choose 1-4.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}