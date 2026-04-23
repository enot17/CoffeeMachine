public class Logic
{
    public CoffeeMachine cf;
    public Drink[] drinks;

    public Logic()
    {
        cf = new CoffeeMachine(400, 540, 120, 10, 550);
        drinks =
        [
            new("Эспрессо", 16, 250, 4),
            new("Капучино", 12, 200, 6, 100),
            new("Латте", 20, 350, 7, 75)
        ];
    }

    public void buy(int index)
    {
        cf.buyDrink(drinks[index]);
    }

    public void coffeeAction()
    {
        
    }

    public void takeMoney()
    {
        throw new NotImplementedException();
    }

    public void clear()
    {
        throw new NotImplementedException();
    }

    public void remain()
    {
        throw new NotImplementedException();
    }
}