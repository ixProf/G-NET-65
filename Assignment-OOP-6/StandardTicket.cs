namespace Assignment_OOP_6;

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; } = string.Empty;

    public override string TicketType => "Standard";

    // Standard: 14% tax on the price
    public override decimal CalculateFinalPrice()
    {
        return Price * 1.14m;
    }

    protected override string SpecificDetails => $"Seat: {SeatNumber} | ";
}
