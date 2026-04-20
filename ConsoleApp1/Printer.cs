class Printer
{
    public void mainMenu()
    {
        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1 - купить напиток");
        Console.WriteLine("2 - добавить ингредиенты");
        Console.WriteLine("3 - забрать деньги");
        Console.WriteLine("4 - очистить");
        Console.WriteLine("5 - посмотреть остаток");
        Console.WriteLine("0 - выход");
    }

    public void buyMenu(Drink[] drinks)
    {
        Console.WriteLine("Выберите напиток:");
        for (int i = 0; i < drinks.Length; i++)
        {
            Console.WriteLine($"{i + 1} - купить {drinks[i].name}");
        }

        Console.WriteLine($"{drinks.Length+1} - назад");
        Console.WriteLine($"0 - закончить");
    }

    public void chooseDrink()
    {
        Console.WriteLine("Напиток куплен");
    }

    public void addIngredients()
    {
        Console.WriteLine("Добавить ингредиенты с новой строки:");
        Console.WriteLine("Кофе:");
        Console.WriteLine("Вода:");
        Console.WriteLine("Молоко:");
        Console.WriteLine("Чашки:");
    }

    public void getMoney()
    {
        Console.WriteLine("Деньги получены");
    }

    public void clean()
    {
        Console.WriteLine("Машина почищена");
    }

    public void remains(CoffeeMachine cf)
    {
        Console.WriteLine(cf.printIngredients());
    }
    
    public void print(string er)
    {
        Console.WriteLine(er);
    }
}