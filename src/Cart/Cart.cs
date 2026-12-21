namespace CartDemo;

public record CartItem(string Name, decimal UnitPrice, int Quantity);

public class Cart
{
    private readonly List<CartItem> _items = [];

    /// <summary>Discount on the whole cart, from 0 to 100.</summary>
    public decimal DiscountPercent { get; set; }

    public void Add(string name, decimal unitPrice, int quantity = 1) =>
        _items.Add(new CartItem(name, unitPrice, quantity));

    public decimal Total() => ApplyDiscount(_items.Sum(i => i.UnitPrice * i.Quantity));

    private decimal ApplyDiscount(decimal amount) => amount * (100 - DiscountPercent) / 100;
}
