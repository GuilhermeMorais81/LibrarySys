namespace LibrarySys.Models;

public class Base
{
    public Guid Id { get; set; }

    public Base() {}

    public Base(Guid id)
    {
        Id = id;
    }
}