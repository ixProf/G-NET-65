namespace Assignment_OOP_4;

class Program
{
    public static void ProcessTicket(Ticket t)
    {
        Console.WriteLine("\n========== Process Single Ticket ==========");
        t.PrintTicket();
    }


    static void Main()
    {

        Cinema cinema = new Cinema();

        cinema.Open();


        Console.WriteLine("\n========== SetPrice Test ==========");


        StandardTicket standard = new StandardTicket()
        {
            TicketId = 1,
            MovieName = "Inception",
            SeatNumber = "A5"
        };


        Console.WriteLine("Setting price directly: 150");

        standard.SetPrice(150);



        VIPTicket vip = new VIPTicket()
        {
            TicketId = 2,
            MovieName = "Avengers",
            LoungeAccess = true,
            ServiceFee = 50
        };


        Console.WriteLine("Setting price with multiplier: 100 x 1.5 = 150");

        vip.SetPrice(100,1.5m);



        IMAXTicket imax = new IMAXTicket()
        {
            TicketId = 3,
            MovieName = "Dune",
            Is3D = false
        };


        imax.SetPrice(180);



        cinema.AddTicket(standard);
        cinema.AddTicket(vip);
        cinema.AddTicket(imax);



        cinema.PrintAllTickets();



        ProcessTicket(vip);



        cinema.Close();

    }
}