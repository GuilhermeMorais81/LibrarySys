using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[OrderItem]")]
public class OrderItem
{
    public Guid OrderId { get; set; }
    public Guid BookId { get; set; }
    [ExplicitKey]
    public Guid OrderItemId { get; set; }
    public byte? Quantity { get; set; }
    [Write(false)]
    public Book? Book { get; set; }

    public OrderItem() {}

    public OrderItem(Guid orderId, Guid bookId, Guid id, byte? quantity, Book book)
    {
        OrderId = orderId;
        BookId = bookId;
        OrderItemId = id;
        Quantity = quantity;
        Book = book;
    }

    public decimal? GetItemValue()
    {
        return Book!.Price * Quantity;
    }

    public override string ToString()
    {
        return $"{Book!.Title} | Price: ${Book.Price} | Quantity: {Quantity}";
    }
}