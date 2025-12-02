namespace University.Models
{
    public class Student
    {
        public Student()
        {
            Name = InputHelper.ReadNonEmptyString("Enter student name: ");
            Faculty = InputHelper.ReadNonEmptyString("Enter faculty: ");
            FacultyNumber = InputHelper.ReadNonEmptyString("Enter faculty number: ");
            GroupNumber = InputHelper.ReadInt("Enter group number: ", 0);
            Grades = new Grades();
        }
        public string Name { get; private set; }
        public string Faculty { get; private set; }
        public string FacultyNumber { get; private set; }
        public int GroupNumber { get; private set; }
        public Grades Grades { get; private set; }

        public override string ToString()
        {
            return $"Name: {Name}, Faculty: {Faculty}, Faculty Number: {FacultyNumber}, Group Number: {GroupNumber}," +
                $" Grades from first semester {String.Join(", ", Grades.Semester1Grades)}" +
                $" Grades from second semester {String.Join(", ", Grades.Semester2Grades)}";
        }
    }
}
