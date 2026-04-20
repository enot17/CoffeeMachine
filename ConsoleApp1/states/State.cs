public class State
{
    private string str;

    public State(string d)
    {
        str = d;
    }
    
    public virtual void print()
    {
        
    }

    public virtual StateType execute(Input i)
    {
        return StateType.exit;
    }
}