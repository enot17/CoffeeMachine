
public class TransferMenuItem(string name) : MenuItem(name)
{
    public Menu target = null;

    public void link(Menu m)
    {
        target = m;
    }
    
}