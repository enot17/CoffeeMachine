public class CoffeeMachine(
    int water,
    int milk,
    int coffee,
    int cup,
    int money)
{
    public int useCount = 0;
    public const int CLEAN_COUNT = 5;
    
    public Result buyDrink(Drink d)
    {
        if (!isNeedCleaning())
        {
            if (isEnoughIngredient(d))
            {
                useCount++;
                water -= d.water;
                coffee -= d.coffee;
                milk -= d.milk;
                cup--;
                money += d.money;
                return new Result();
            }
            else
            {
                return new Error("Не хватает ингредиентов");
            }
        }
        else
        {
            return new Error("Нужна очистка");
        }
    }

    public bool isEnoughIngredient(Drink d)
    {
        return water >= d.water &&
               milk >= d.milk &&
               coffee >= d.coffee &&
               cup > 0;
    }

    public bool isNeedCleaning() => useCount >= CLEAN_COUNT;

    public void addIngredients(int water = 0, int milk = 0, int coffee = 0, int cup = 0)
    {
        water += water;
        milk += milk;
        coffee += coffee;
        cup += cup;
    }

    public void clean() => useCount = 0;

    public void takeMoney() => money = 0;

    public string printIngredients()
    {
        return $"""
                Coffee Machine:
                coffee: {coffee},
                water: {water},
                milk: {milk},
                cups: {cup},
                money: {money}
                """;
    }
}