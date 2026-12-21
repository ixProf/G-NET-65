namespace Assignment_OOP_6;

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();

        cinema.Open();


        // a. A plain Ticket cannot be created, the compiler prevents it:
        // Ticket t = new Ticket("Test", 100);  // ERROR: Cannot create an instance of the abstract type 'Ticket'


        // b. Create one of each ticket type and book them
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


        // c. Add them to the Cinema and print (goes through Cinema.Reporting.cs)
        cinema.AddTicket(standard);
        cinema.AddTicket(vip);
        cinema.AddTicket(imax);

        cinema.PrintAllTickets();


        // d. Polymorphism: Ticket[] holding different types, each calculates its own final price
        Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");

        Ticket[] tickets = { standard, vip, imax };

        foreach (Ticket ticket in tickets)
        {
            Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.CalculateFinalPrice():F2}");
        }


        // e. Extension method on a ticket
        Console.WriteLine("\n--- Extension Method: Receipt ---");
        Console.WriteLine(vip.GenerateReceipt());


        // f. Extension method on the ticket array
        Console.WriteLine("\n--- Extension Method: Total Revenue ---");
        Console.WriteLine($"Total Revenue: {tickets.CalculateTotalRevenue():F2}");


        // g. Close the Cinema
        cinema.Close();
    }
}
