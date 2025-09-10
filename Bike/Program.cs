using Bike;

internal class Program
{
    private static void Main(string[] args)

    {
        Ride b = new BikeRide();

        Console.WriteLine(b.Charge(-1));

        b=new CarRide();

        Console.WriteLine( b.Charge(12));
    }
}