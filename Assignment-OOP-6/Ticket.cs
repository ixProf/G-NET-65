namespace Assignment_OOP_6;

public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    public int TicketId { get; set; }
    public string MovieName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsBooked { get; private set; }


    // ---------- Abstract members: every child MUST provide its own version ----------
    public abstract string TicketType { get; }

    public abstract decimal CalculateFinalPrice();


    // ---------- Virtual member: has a default, the child MAY override it ----------
    protected virtual string SpecificDetails => "";


    // ---------- Concrete members: shared by all ticket types ----------
    public void SetPrice(decimal price)
    {
        Price = price;
    }


    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }


    public void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | {TicketType} | {SpecificDetails}Price: {Price:0.##} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }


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


    // The clone is a new ticket, so it starts as not booked.
    // If a reference-type field is added later, copy it manually here (deep copy).
    public object Clone()
    {
        Ticket copy = (Ticket)MemberwiseClone();
        copy.IsBooked = false;
        return copy;
    }
}
