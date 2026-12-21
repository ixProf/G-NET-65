namespace Assignment_OOP_5;

public static class BookingHelper
{
    // Works with any object that implements IPrintable (interface polymorphism)
    public static void PrintAll(IPrintable[] items)
    {
        foreach (IPrintable item in items)
        {
            item.Print();
        }
    }
}
