public class Teacher : Person
{
    private string _department;
    private string _officeLocation;
    public Teacher(string id, string firstName, string lastName, string email, int age, string department, string officeLocation)
    : base(id, firstName, lastName, email, age)
    {
        _department = department;
        _officeLocation = officeLocation;
    }
    public override string GetDetails()
    {
        return $"{base.GetDetails()} \n Department: {_department}, Office Location: {_officeLocation}";
    }
    public override string GetSaveString()
    {
        return $"{base.GetSaveString()}|{_department}|{_officeLocation}";
    }
}