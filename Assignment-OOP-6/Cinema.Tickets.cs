namespace Assignment_OOP_6;

// File 2: ticket operations (adding, booking)
public partial class Cinema
{
    private Ticket[] tickets = new Ticket[10];
    private int count = 0;


    public void AddTicket(Ticket ticket)
    {
        tickets[count++] = ticket;
    }


    public bool BookTicket(int ticketId)
    {
        for (int i = 0; i < count; i++)
        {
            if (tickets[i].TicketId == ticketId)
            {
                return tickets[i].Book();
            }
        }

        return false;
    }
}
