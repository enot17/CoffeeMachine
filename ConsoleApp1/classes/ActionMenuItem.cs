public delegate Result Action(Drink val);
public delegate void ChangeState(StateType s);

public class ActionMenuItem(string name, Action action) : MenuItem(name)
{
    
}