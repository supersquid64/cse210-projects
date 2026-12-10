using System;
using System.Xml.Schema;

class Program
{
    static Fraction fraction1 = new Fraction();
    static Fraction fraction2 = new Fraction();
    static Fraction fraction3 = new Fraction(8);
    static Fraction fraction4 = new Fraction(5,6);
    static Fraction fraction5 = new Fraction(6,5);
        static void Main(string[] args)
    {
        fraction1.SetTop(3);
        Console.WriteLine(fraction1.GetTop());
        fraction1.SetBottom(6);
        Console.WriteLine(fraction1.GetBottom());
        Console.WriteLine(fraction1.GetFractionString());
        Console.WriteLine(fraction1.GetDecimalValue());
        Console.WriteLine(fraction2.GetFractionString());
        Console.WriteLine(fraction2.GetDecimalValue());
        Console.WriteLine(fraction3.GetFractionString());
        Console.WriteLine(fraction3.GetDecimalValue());
        Console.WriteLine(fraction4.GetFractionString());
        Console.WriteLine(fraction4.GetDecimalValue());
        Console.WriteLine(fraction5.GetFractionString());
        Console.WriteLine(fraction5.GetDecimalValue());
    }
}