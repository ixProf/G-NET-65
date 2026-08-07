namespace Assignment_OOP_3;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }

    public decimal ServiceFee => 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price + ServiceFee} EGP | After Tax: {(Price + ServiceFee) * 1.14m:F2} EGP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: 50 EGP";
    }
}