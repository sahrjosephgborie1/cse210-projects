public class Course
{
    private string _courseCode;
    private string _title;
    private int _credits;
    public Course(string code, string title, int credits)
    {
        _courseCode = code;
        _title = title;
        _credits = credits;
    }
    public string GetDetails()
    {
        return $"{_courseCode} - {_title} - {_credits} Credits";
    }
    public void SetCourseCode(string course)
    {
        _courseCode = course;
    }
    public void SetCredits(int credits)
    {
        _credits = credits;
    }
}