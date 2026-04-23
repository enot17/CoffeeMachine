public delegate void Action();

public class ActionMenuItem:MenuItem
{
    public Action action;

    public ActionMenuItem(string n, Action a)
    {
        name = n;
        action = a;
    }

    public void run()
    { 
        action();
    }
}