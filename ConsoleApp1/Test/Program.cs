// See https://aka.ms/new-console-template for more information

int[] arr = { 1, 2, 3, 4, 5, 6 };
string name = "John Doe";

foreach (char i in name) // int i; i< arr.length; i++
{
    Console.WriteLine(i);
}

Console.WriteLine("Hello, World!");



class MedicalAppointment
{
    private string _patientName;
    private DateTime _date;

    public DateTime GetDate() => _date;

    public MedicalAppointment(string patientName): this(patientName, 7)
    {
        
    }

    public MedicalAppointment(string patientName, int daysFromNow)
    {
        _patientName = patientName;
        _date = DateTime.Now.AddDays(daysFromNow);
    }

    public MedicalAppointment(string patientName, DateTime date)
    {
        _patientName = patientName;
        _date = date;

    }

    public void Reschedule(DateTime newDate)
    {
        _date = newDate;
    }
   
    public void RescheduleByProvidingDate(int newMonth, int newDay)
    {
        _date = new DateTime(_date.Year, newMonth, newDay);
    }

    public void ReschduleByAddingDate(int monthsToAdd, int daysToAdd)
    {
        _date = new DateTime(
            _date.Year,
            _date.Month + monthsToAdd,
            _date.Day + daysToAdd
            );
    }
}


//public class Triangle
//{
//    //your code goes here
//    private int Base;
//    private int Height;

//    public Triangle(int triangleBase, int triangleHeight)
//    {
//        Base = triangleBase;
//        Height = triangleHeight;
//    }
//    public int CalculateArea()
//    {
//        return ((Base * Height) / 2);
//    }
//    public String AsString()
//    {
//        return ($"Base is {Base}, height is {Height}");
//    }

    
//}