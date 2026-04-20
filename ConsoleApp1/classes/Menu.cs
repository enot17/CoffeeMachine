public class Menu
{
    public string name;
    public List<MenuItem> items = new List<MenuItem>();

    public Menu(string n)
    {
        name = n;
    }

    public void link(int index, Menu m)
    {
        TransferMenuItem tmi = items[index] as TransferMenuItem;
        tmi.target = m;
    }

    public void add(MenuItem mi)
    {
        items.Add(mi);
    }

    public void print()
    {
        Console.WriteLine(name);
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].name}");
        }
    }
}