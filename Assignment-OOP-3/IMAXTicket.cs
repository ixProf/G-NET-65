namespace Assignment_OOP_3;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, is3D ? price + 30 : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}