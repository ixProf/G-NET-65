using System;

namespace MovieBooking
{
    class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n--- Enter data for Ticket {i + 1} ---");

                Console.Write("Movie name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket type (Standard/VIP/Premium): ");
                TicketType type;
                while (!Enum.TryParse(Console.ReadLine(), true, out type))
                {
                    Console.Write("Invalid type. Enter Standard, VIP, or Premium: ");
                }

                Console.Write("Seat row (letter): ");
                char row = Console.ReadLine()[0];

                Console.Write("Seat number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket ticket = new Ticket(movieName, type, new SeatLocation(row, number), price);
                cinema.AddTicket(ticket);
            }

            Console.WriteLine("\n--- All Booked Tickets ---");
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];
                if (t != null)
                    Console.WriteLine(t);
            }

            Console.Write("\nEnter a movie name to search for: ");
            string searchName = Console.ReadLine();
            Ticket found = cinema[searchName];
            Console.WriteLine(found != null
                ? $"Found: {found}"
                : "No ticket found for that movie.");

            Console.WriteLine($"\nTotal tickets sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine($"Booking Reference 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"\nGroup discount total for 5 tickets @ 80 EGP each: {groupTotal:F2} EGP");
        }
    }
}
