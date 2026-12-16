
public class Rectangle : Shape
{
    double _length;
    double _width;

    public Rectangle(string color, double length, double width){
        _length = length;
        _width = width;
        base.SetColor(color);
    }
    public override double GetArea()
    {
        return ((_length * 2) + (_width * 2));
    }
}