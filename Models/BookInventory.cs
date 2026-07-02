using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[BookInventory]")]
public class BookInventory
{
    public Guid BookId { get; set; }
    [ExplicitKey]
    public Guid BookInventoryId { get; set; }
    public short? Quantity { get; set; }

    public BookInventory() {}

    public BookInventory(Guid id, Guid bookId, short? quantity)
    {
        BookId = bookId;
        BookInventoryId = id;
        Quantity = quantity;
    }
}