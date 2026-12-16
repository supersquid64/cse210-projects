
public class Circle : Shape
{
    double _radius;

    public Circle(string color, double radius){
        _radius = radius;
        base.SetColor(color);
    }
    public override double GetArea()
    {
        return (_radius * _radius * Math.PI);
    }
}