namespace Assignment_OOP_5;

public interface IBookable
{
    bool IsBooked { get; }

    bool Book();

    bool Cancel();
}
