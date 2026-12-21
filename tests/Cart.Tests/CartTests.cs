using CartDemo;

namespace CartDemo.Tests;

public class CartTests
{
    [Fact]
    public void Empty_cart_totals_zero()
    {
        Assert.Equal(0m, new Cart().Total());
    }

    [Fact]
    public void Total_sums_price_times_quantity()
    {
        var cart = new Cart();
        cart.Add("Pen", 2.50m, 4);
        cart.Add("Notebook", 5m);

        Assert.Equal(15m, cart.Total());
    }
}
