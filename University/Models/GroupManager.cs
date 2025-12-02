namespace University.Models
{
    public static class GroupManager
    {
        public static Dictionary<int, double> GetAverageGradeForAllGroups(List<Student> students)
        {

            if (students.Count == 0)
                throw new InvalidOperationException("No students found");

            return students
                .GroupBy(s => s.GroupNumber)
                .ToDictionary(
                    g => g.Key,
                    g => g.Average(s => s.Grades.GetAverageGrade())
                );
        }

        public static (double min, double max) GetMinMaxAverageGradeForGroup(List<Student> students, int group)
        {
            InputHelper.ValidatePositiveInt(group);
            var groupAverageGrades = students
                .Where(s => s.GroupNumber == group)
                .Select(s => s.Grades.GetAverageGrade())
                .ToList();

            if (groupAverageGrades.Count == 0)
                throw new InvalidOperationException("No students found in the specified group.");

            double min = groupAverageGrades.Min();
            double max = groupAverageGrades.Max();

            return (min, max);
        }


    }
}
