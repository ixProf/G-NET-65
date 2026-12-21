namespace Assignment_OOP_6;

public static class TicketExtensions
{
    // Extension method on a single Ticket
    public static string GenerateReceipt(this Ticket ticket)
    {
        return string.Join(Environment.NewLine, new[]
        {
            "========== RECEIPT ==========",
            $"  Movie    : {ticket.MovieName}",
            $"  Type     : {ticket.TicketType}",
            $"  Price    : {ticket.Price:0.##}",
            $"  Final    : {ticket.CalculateFinalPrice():F2}",
            $"  Status   : {(ticket.IsBooked ? "Booked" : "Not Booked")}",
            "============================="
        });
    }


    // Extension method on an array of Tickets (only booked tickets count as revenue)
    public static decimal CalculateTotalRevenue(this Ticket[] tickets)
    {
        decimal total = 0;

        foreach (Ticket ticket in tickets)
        {
            if (ticket != null && ticket.IsBooked)
            {
                total += ticket.CalculateFinalPrice();
            }
        }

        return total;
    }
}
