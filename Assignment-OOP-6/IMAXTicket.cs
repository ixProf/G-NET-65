namespace Assignment_OOP_6;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public override string TicketType => "IMAX";

    // IMAX: 14% tax on the price
    public override decimal CalculateFinalPrice()
    {
        return Price * 1.14m;
    }

    protected override string SpecificDetails => $"3D: {(Is3D ? "Yes" : "No")} | ";
}
