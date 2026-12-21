namespace Assignment_OOP_6;

public interface IBookable
{
    bool IsBooked { get; }

    bool Book();

    bool Cancel();
}
