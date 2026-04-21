public class BuyMenuItem : MenuItem
{
    private Drink drink;

    public BuyMenuItem(Drink d) : base(d.name)
    {
        drink = d;
    }
}