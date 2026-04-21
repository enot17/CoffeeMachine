public class Result
{
    public string text = "";

    public Result() {}
    
    public Result(string s)
    {
        text = s;
    }

    public void print()
    {
        Console.WriteLine(text);
    }
}