public abstract class Person
{
    private string _id;
    private string _firstName;
    private string _lastName;
    private int _age;
    private string _email;

    public Person(string id, string firstName, string lastName, string email, int age)
    {
        _id= id;
        _firstName = firstName;
        _lastName = lastName;
        _age = age;
        _email = email;
    }
    public string GetID()
    {
        return _id;
    }
    public virtual string GetDetails()
    {
        return $"{GetType()}: ID: {_id}, FirstName: {_firstName} LastName: {_lastName}, Email: {_email}, Age: {_age}";
    }
    public virtual string GetSaveString()
    {
        return $"{GetType()}|{_id}|{_firstName}|{_lastName}|{_email}|{_age}";
    }
    
}