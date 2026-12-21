namespace Assignment_OOP_5;

public class Cinema
{
    private IPrintable[] tickets = new IPrintable[10];
    private int count = 0;


    public void Open()
    {
        Console.WriteLine("=== Cinema Opened ===");
    }


    public void AddTicket(Ticket ticket)
    {
        tickets[count++] = ticket;
    }


    public void PrintAllTickets()
    {
        for (int i = 0; i < count; i++)
        {
            tickets[i].Print();
        }
    }


    public void Close()
    {
        Console.WriteLine("=== Cinema Closed ===");
    }
}
