public abstract class Goal
{
    private string _ShortName;
    private string _description;
    private string _points;

    public Goal(string name, string description, string points)
    {
        _ShortName = name;
        _description = description;
        _points = points;
    }

    // Getters
    public string GetName()
    {
        return _ShortName;
    }
    public string GetDescription()
    {
        return _description;
    }
    public void SetPoint(string point)
    {
        _points = point;
    }
    public string GetPoints()
    {
        return _points;
    }
    public abstract void RecordEvent();
    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        return $"[] {_ShortName} ({_description},{_points})";
    }

    public abstract string GetStringRepresentation();
}