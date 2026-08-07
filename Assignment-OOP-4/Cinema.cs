namespace Assignment_OOP_4;

public class Cinema
{
    private Ticket[] tickets = new Ticket[10];
    private int count = 0;


    public void Open()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        Console.WriteLine("Projector started.");
    }


    public void AddTicket(Ticket ticket)
    {
        tickets[count++] = ticket;
    }


    public void PrintAllTickets()
    {
        Console.WriteLine("\n========== All Tickets ==========");

        for(int i = 0; i < count; i++)
        {
            tickets[i].PrintTicket();
        }
    }


    public void Close()
    {
        Console.WriteLine("\n========== Cinema Closed ==========");
        Console.WriteLine("Projector stopped.");
    }
}