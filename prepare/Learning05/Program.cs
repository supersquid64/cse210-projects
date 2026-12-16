using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        Square square = new Square("Blue", 6);
        shapes.Add(square);
        Rectangle rectangle = new Rectangle("Yello", 3, 7);
        shapes.Add(rectangle);
        Circle circle = new Circle("Purple", 4);
        shapes.Add(circle);
        foreach(Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area}.");
        }
    }
}