using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    using System;
    using System.Collections.Generic;

    public class BookingSystem
    {
        private List<Room> rooms = new List<Room>();
        private List<Reservation> reservations = new List<Reservation>();

        public void AddRoom(Room room)
        {
            rooms.Add(room);
        }

        public void BookRoom(int roomId, Guest guest)
        {
            Room foundRoom = null;

            foreach (Room room in rooms)
            {
                if (room.RoomId == roomId)  // changed here
                {
                    foundRoom = room;
                    break;
                }
            }

            if (foundRoom == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }

            if (foundRoom.Book())
            {
                reservations.Add(new Reservation(guest, foundRoom));
                Console.WriteLine($"{guest.Name}: Room booked successfully.");
            }
            else
            {
                Console.WriteLine($"{guest.Name}: Room already booked.");
            }
        }

        public void CancelBooking(int roomId, Guest guest)
        {
            Reservation foundReservation = null;

            foreach (Reservation reservation in reservations)
            {
                if (reservation.Room.RoomId == roomId && reservation.Guest.GuestId == guest.GuestId) // changed here
                {
                    foundReservation = reservation;
                    break;
                }
            }

            if (foundReservation != null)
            {
                foundReservation.Room.CancelBooking();
                reservations.Remove(foundReservation);
                Console.WriteLine($"{guest.Name}: Booking cancelled.");
            }
            else
            {
                Console.WriteLine($"{guest.Name}: No booking found to cancel.");
            }
        }
    }

}
