public abstract class Shape
{
    private string _color;

    public Shape(string color)
    {
        _color = color;
    }
    // Getters and setter
    public string GetColor()
    {
        return _color;
    }
    public void SetColor(string color)
    {
        _color = color;
    }


    public abstract double GetArea();

    // public virtual double GetArea()
    // {
    //     return 0;
    // }
    //     public static void DisplayShapeInfo(Shape shape)
    // {
    //     double area = shape.GetArea();
    //     Console.WriteLine($"Color: {shape.GetColor()} | Area: {area}");
    // }
}