using Hotel;

internal class Program
{
    private static void Main(string[] args)
    {
        BookingSystem system = new BookingSystem();

        Room room101 = new Room(101, "Deluxe", 3000);
        system.AddRoom(room101);

        Guest guest1 = new Guest(1, "Guest1");
        Guest guest2 = new Guest(2, "Guest2");

        system.BookRoom(101, guest1);       // Should book
        system.BookRoom(101, guest2);       // Already booked
        system.CancelBooking(101, guest1);  // Cancel
        system.BookRoom(101, guest2);
    }
}