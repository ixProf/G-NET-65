namespace Assignment_OOP_4;

public class Ticket
{
    public int TicketId { get; set; }
    public string MovieName { get; set; }
    public decimal Price { get; set; }

    public decimal PriceAfterTax
    {
        get
        {
            return Price * 1.14m;
        }
    }


    public virtual void PrintTicket()
    {
        Console.WriteLine($"Ticket ID: {TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP");
    }


    public void SetPrice(decimal price)
    {
        Price = price;
    }


    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }
}