public delegate void ArrayAction(int index);


public class ActionArrayMenuItem : MenuItem
{
    private int index;
    public ArrayAction action;

    public ActionArrayMenuItem(string n, int i, ArrayAction a)
    {
        name = n;
        action = a;
    }

    public void run()
    {
        action(index);
    }
}