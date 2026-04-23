
public class Ok:Result
{
    public int value = 0;
    public string message;
    
    public Ok(int v)
    {
        value = v;
    }
    
    public Ok(string m)
    {
        this.message = m;
    }
}