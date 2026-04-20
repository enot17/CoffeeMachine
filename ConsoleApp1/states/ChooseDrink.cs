
public class ChooseDrink:State
{
    public ChooseDrink(string d) : base(d)
    {
    }

    public override void print()
    {
        Console.WriteLine();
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