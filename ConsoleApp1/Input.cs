public class Input
{
    public int number;
    
    public void get()
    {
        Console.Write("> ");
        bool okParse = int.TryParse(Console.ReadLine(), out number);
        if (!okParse)
        {
            number = -1;
        }
    }

    public bool isOk() => number != -1;
}