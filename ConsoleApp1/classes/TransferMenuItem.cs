
public class TransferMenuItem : MenuItem
{
    public Menu target = null;

    public TransferMenuItem(string name, Menu m):base(name)
    {
        target = m;
    }
}