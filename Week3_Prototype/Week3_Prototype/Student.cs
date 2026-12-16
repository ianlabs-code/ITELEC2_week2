namespace Week3_Prototype;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public int YearLevel { get; set; }

    public Student()
    {
    }

    public Student(int studentId, string fullName, string course, int yearLevel)
    {
        StudentId = studentId;
        FullName = fullName;
        Course = course;
        YearLevel = yearLevel;
    }

    public override string ToString()
    {
        return $"{FullName} ({Course} - Year {YearLevel})";
    }
}