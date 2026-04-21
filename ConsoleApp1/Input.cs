public class Input
{
    public Result get()
    {
        int number;
        Console.Write("> ");
        bool okParse = int.TryParse(Console.ReadLine(), out number);
        if (okParse)
        {
            return new Ok(number);
        }
        return new Error("Не правильный ввод");
    }
}