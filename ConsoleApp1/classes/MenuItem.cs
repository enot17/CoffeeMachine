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

    public string print()
    {
        return name;
    }
}