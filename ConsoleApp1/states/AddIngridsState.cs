

public class AddIngridsState:State
{
    public AddIngridsState(string d) : base(d)
    {
    }

    public override void print()
    {
        Console.WriteLine("Добавить ингредиенты");

    }

    public override StateType execute(Input i)
    {
            Console.WriteLine("Добавить кофе:");
            Console.WriteLine("Добавить воды:");
            Console.WriteLine("Добавить молока:");
            Console.WriteLine("Добавить чашки:");
            return StateType.exit;
    }
}