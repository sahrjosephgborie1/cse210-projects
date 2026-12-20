public class Student : Person
{
    private string _major;
    private string _program;
    private string _wassceGrades;

    public override string GetDetails()
    {
        return $"{base.GetDetails()} \nMajor: {_major}, Course: {_program}, Wassce-Grades: {_wassceGrades}";
    }
    public Student(string id, string firstName, string lastName, string email, int age, string major,string program, string grades)
    : base(id, firstName, lastName, email, age)
    {
        _major = major;
        _wassceGrades = grades;
        _program = program;
    }
    public override string GetSaveString()
    {
        return $"{base.GetSaveString()}|{_major}|{_program}|{_wassceGrades}";
    }
    public string GetProgram()
    {
        return _program;
    }
    public void SetGrades(string grades)
    {
        _wassceGrades = grades;
    }

}