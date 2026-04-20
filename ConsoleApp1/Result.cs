public class Result
{
    public string okText = "";
    public string errorText = "";
    public bool ok;

    public Result()
    {
        ok = true;
    }

    public Result(string et = "", string ot = "")
    {
        errorText = et;
        okText = ot;
    }
    
    public Result(string et)
    {
        errorText = et;
    }

    public string to_string()
    {
        if (ok)
        {
            return okText;
        }

        return errorText;
    }
}