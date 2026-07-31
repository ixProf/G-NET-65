using System;

namespace MovieBooking
{
    public class Ticket
    {
        private string movieName;
        private double price;

        private static int ticketCounter = 0;

        public int TicketId { get; private set; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrEmpty(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax => price * 1.14;

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

            ticketCounter++;
            TicketId = ticketCounter;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public override string ToString()
        {
            return $"TicketId: {TicketId} | Movie: {MovieName} | Type: {Type} | " +
                   $"Seat: {Seat} | Price: {Price:F2} EGP | PriceAfterTax: {PriceAfterTax:F2} EGP";
        }
    }
}
