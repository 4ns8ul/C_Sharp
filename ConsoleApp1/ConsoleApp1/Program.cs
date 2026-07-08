// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//// DateTime function usage
////Format: new DateTime(year, month, day, hours, min, sec)

//var internationalLaptopDay = new DateTime(2026, 6, 22);

//Console.WriteLine($"The year is: {internationalLaptopDay.Year} & the month is: {internationalLaptopDay.Month} & the day is {internationalLaptopDay.DayOfWeek}");

//var internationalLaptopDay2 = internationalLaptopDay.AddYears(1);
//Console.WriteLine($"The year is: {internationalLaptopDay2.Year}");
//Console.WriteLine($"The month is: {internationalLaptopDay2.Month}");
//Console.WriteLine($"The day is {internationalLaptopDay2.DayOfWeek}");


var rectangle = new Rectangle(2, 3);
var calculator = new MeasurementsOfShapes();
Console.WriteLine($"Rectangle width: {rectangle.Height}");
Console.WriteLine($"Rectangle width: {rectangle.Width}");
Console.WriteLine($"Perimeter of the rectangle is: {calculator.CalculateRectanglePerimeter(rectangle)}");
Console.WriteLine($"Area of the rectangle is: {calculator.CalculateRectangleArea(rectangle)}");

var rectangle2 = new Rectangle(5, 10);
Console.WriteLine($"Rectangle width: {rectangle2.Height}");
Console.WriteLine($"Rectangle width: {rectangle2.Width}");
Console.WriteLine($"Perimeter of the rectangle is: {calculator.CalculateRectanglePerimeter(rectangle2)}");
Console.WriteLine($"Area of the rectangle is: {calculator.CalculateRectangleArea(rectangle2)}");

Console.ReadKey();

class Rectangle
{
    public int Width;
    public int Height;

    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }

}
class MeasurementsOfShapes
{
    public int CalculateRectanglePerimeter(Rectangle rectangle)
    {
        return (2 * (rectangle.Width + rectangle.Height));
    }

    public int CalculateRectangleArea(Rectangle rectangle)
    {
        return (rectangle.Width * rectangle.Height);
    }
}