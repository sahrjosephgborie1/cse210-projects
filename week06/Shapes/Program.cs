using System;
using System.Drawing;
using System.Runtime.Intrinsics.Arm;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");
                List<Shape> listOfShapes = new List<Shape>();

        // Square
        Square square1 = new Square("Red", 4);
        listOfShapes.Add(square1);
        // Rectangle
        Rectangle rectangle1 = new Rectangle("Blue", 4,5);
        listOfShapes.Add(rectangle1);
        // Circle
        Circle circle1 = new Circle("Green", 3);
        listOfShapes.Add(circle1);      

        foreach (Shape s in listOfShapes)
        {
            string color = s.GetColor();

            double area = s.GetArea();

            Console.WriteLine($"The {color} shape has an area of {area:F2}.");
        }

        // Shape.DisplayShapeInfo(square1);
        // Shape.DisplayShapeInfo(rectangle1);
        // Shape.DisplayShapeInfo(circle1);
    }
}