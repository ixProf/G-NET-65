namespace Assignment_OOP_3;

using System;

public class Cinema
{
    public string CinemaName { get; set; }

    private Projector projector = new Projector();

    private Ticket[] tickets = new Ticket[20];

    public Cinema(string name)
    {
        CinemaName = name;
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return;
            }
        }

        Console.WriteLine("Cinema is Full.");
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("========== All Tickets ==========");

        foreach (Ticket ticket in tickets)
        {
            if (ticket != null)
                Console.WriteLine(ticket);
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine();
        Console.WriteLine("========== Cinema Closed ==========");
        projector.Stop();
    }
}