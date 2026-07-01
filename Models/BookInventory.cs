using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[BookInventory]")]
public class BookInventory : Base
{
    public Guid BookId { get; set; }
    public short? Quantity { get; set; }

    public BookInventory() {}

    public BookInventory(Guid id, Guid bookId, short? quantity) : base(id)
    {
        BookId = bookId;
        Quantity = quantity;
    }
}