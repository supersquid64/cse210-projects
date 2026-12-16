
public class Square : Shape
{
    double _sideLength;
    public Square(string color, double sideLength){
        _sideLength = sideLength;
        base.SetColor(color);
    }
    public override double GetArea()
    {
        return (_sideLength * 4);
    }
}