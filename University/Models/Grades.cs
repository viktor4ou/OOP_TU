namespace University.Models;

public class Grades
{
    private const int NumberOfSubjects = 5;
    public Grades()
    {
        Semester1Grades = new double[NumberOfSubjects];
        InputGrades(Semester1Grades);
        Semester2Grades = new double[NumberOfSubjects];
        InputGrades(Semester2Grades);
    }

    public double[] Semester1Grades { get; private set; }
    public double[] Semester2Grades { get; private set; }

    public double GetAverageGrade()
    {
        int totalSubjects = Semester1Grades.Length + Semester2Grades.Length;
        double sum = Semester1Grades.Sum() + Semester2Grades.Sum();

        return sum / totalSubjects;
    }
    private void InputGrades(double[] semesterGrades)
    {
        int index = 0;
        while (index < semesterGrades.Length)
        {
            Console.Write($"Enter grade for subject {index + 1}: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double grade) && grade >= 2 && grade <= 6)
            {
                semesterGrades[index++] = grade;
                continue;
            }

            Console.WriteLine("Invalid grade. Please enter a grade between 2 and 6.");
        }

    }


}
