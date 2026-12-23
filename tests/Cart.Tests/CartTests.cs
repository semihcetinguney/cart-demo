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

    [Fact]
    public void Small_order_pays_shipping()
    {
        var cart = new Cart();
        cart.Add("Notebook", 5m);

        Assert.Equal(4.95m, cart.ShippingCost());
    }

    [Fact]
    public void Large_order_ships_for_free()
    {
        var cart = new Cart();
        cart.Add("Backpack", 80m);

        Assert.Equal(0m, cart.ShippingCost());
    }
}
