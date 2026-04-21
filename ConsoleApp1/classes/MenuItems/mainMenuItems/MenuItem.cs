public class MenuItem
{
    public virtual string name { get; set; }

    public MenuItem()
    {
    }

    public MenuItem(string n)
    {
        name = n;
    }

    public virtual Result execute()
    {
        return new Result();
    }

    public virtual string print()
    {
        return name;
    }
}