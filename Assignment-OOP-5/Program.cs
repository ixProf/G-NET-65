namespace Assignment_OOP_5;

class Program
{
    static void Main()
    {
        // a. Create a Cinema and open it
        Cinema cinema = new Cinema();

        cinema.Open();


        // b. Create one of each ticket type, book them, and add them to the Cinema
        StandardTicket standard = new StandardTicket()
        {
            TicketId = 1,
            MovieName = "Inception",
            SeatNumber = "A5"
        };
        standard.SetPrice(80);


        VIPTicket vip = new VIPTicket()
        {
            TicketId = 2,
            MovieName = "Avengers",
            LoungeAccess = true,
            ServiceFee = 50
        };
        vip.SetPrice(200);


        IMAXTicket imax = new IMAXTicket()
        {
            TicketId = 3,
            MovieName = "Dune",
            Is3D = true
        };
        imax.SetPrice(130);


        standard.Book();
        vip.Book();
        imax.Book();

        cinema.AddTicket(standard);
        cinema.AddTicket(vip);
        cinema.AddTicket(imax);


        // c. Print all tickets through the Cinema
        Console.WriteLine("\n--- All Tickets ---");
        cinema.PrintAllTickets();


        // d. Clone a VIP ticket, change the clone, and print both
        Console.WriteLine("\n--- Clone Test ---");

        VIPTicket vipClone = (VIPTicket)vip.Clone();
        vipClone.TicketId = 4;
        vipClone.MovieName = "Interstellar";

        Console.Write("Original : ");
        vip.Print();

        Console.Write("Clone    : ");
        vipClone.Print();


        // e. Cancel one ticket and reprint it
        Console.WriteLine("\n--- After Cancellation ---");
        standard.Cancel();
        standard.Print();


        // f. Use the utility method to print an array of printable tickets
        Console.WriteLine("\n--- BookingHelper.PrintAll ---");
        IPrintable[] printables = { standard, vip, imax };
        BookingHelper.PrintAll(printables);


        // g. Close the Cinema
        Console.WriteLine();
        cinema.Close();
    }
}
