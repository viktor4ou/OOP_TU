namespace University.Models
{
    public static class StudentsRepository
    {
        private const string FilePath = "../../../students.txt";

        public static void SaveToFile(List<Student> students)
        {
            List<string> lines = new();

            foreach (var student in students)
            {
                lines.Add(student.ToString());
            }

            File.WriteAllLines(FilePath, lines);
        }
    }
}
