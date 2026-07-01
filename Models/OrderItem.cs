using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[OrderItem]")]
public class OrderItem : Base
{
    public Guid OrderId { get; set; }
    public Guid BookId { get; set; }
    public byte? Quantity { get; set; }
    [Write(false)]
    public Book? Book { get; set; }

    public OrderItem() {}

    public OrderItem(Guid orderId, Guid bookId, Guid id, byte? quantity, Book book) : base(id)
    {
        OrderId = orderId;
        BookId = bookId;
        Quantity = quantity;
        Book = book;
    }

    public decimal getItemValue()
    {
        return (decimal)(Book.Price * Quantity);
    }
}