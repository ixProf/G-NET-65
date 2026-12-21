namespace Assignment_OOP_5;

public class Ticket : IPrintable, IBookable, ICloneable
{
    public int TicketId { get; set; }
    public string MovieName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsBooked { get; private set; }

    public decimal PriceAfterTax
    {
        get
        {
            return Price * 1.14m;
        }
    }


    // Each child overrides these two to add its own details
    protected virtual string TicketType => "Ticket";

    protected virtual string SpecificDetails => "";


    public void SetPrice(decimal price)
    {
        Price = price;
    }


    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }


    // IPrintable
    public virtual void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | {TicketType} | {SpecificDetails}Price: {Price:0.##} | After Tax: {PriceAfterTax:0.##} | Booked: {(IsBooked ? "Yes" : "No")}");
    }


    // IBookable
    public bool Book()
    {
        if (IsBooked)
        {
            return false;
        }

        IsBooked = true;
        return true;
    }


    public bool Cancel()
    {
        if (!IsBooked)
        {
            return false;
        }

        IsBooked = false;
        return true;
    }


    // ICloneable
    // MemberwiseClone copies every field into a new independent object.
    // All fields here are value types or string (immutable), so the copy is fully independent.
    // If a reference-type field is added later, it must be copied manually here (deep copy).
    // The clone is a new ticket, so it starts as not booked.
    public virtual object Clone()
    {
        Ticket copy = (Ticket)MemberwiseClone();
        copy.IsBooked = false;
        return copy;
    }
}
