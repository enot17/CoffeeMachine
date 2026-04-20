public class MainMenuState : State
{
    public MainMenuState(string d) : base(d)
    {
    }

    public override void print()
    {
        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1 - купить напиток");
        Console.WriteLine("2 - добавить ингредиенты");
        Console.WriteLine("3 - забрать деньги");
        Console.WriteLine("4 - очистить");
        Console.WriteLine("5 - посмотреть остаток");
        Console.WriteLine("0 - выход");
    }

    public override StateType execute(Input i)
    {
        if (i.isOk())
        {
            return i.number switch
            {
                1 => StateType.chooseDrink,
                2 => StateType.addIngrids,
                3 => StateType.takeMoney,
                4 => StateType.clean,
                5 => StateType.remain,
                _ => StateType.error
            };
        }
        return StateType.error;
    }
}