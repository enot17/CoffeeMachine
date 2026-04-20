public class Drink
{
    public string name;
    public int coffee;
    public int water;
    public int milk;
    public int money;

    public Drink(string name, int coffee, int water, int money, int milk = 0)
    {
        this.name = name;
        this.water = water;
        this.coffee = coffee;
        this.milk = milk;
        this.money = money;
    }
}