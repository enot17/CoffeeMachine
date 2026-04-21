public class Program
{
    public static  void Main()
    {
        CoffeeMachine cf = new CoffeeMachine(400, 540, 120, 10, 550);
        Drink[] drinks =
        [
            new("Эспрессо", 16, 250, 4),
            new("Капучино", 12, 200, 6, 100),
            new("Латте", 20, 350, 7, 75)
        ];

        Proga proga = new Proga();

        Menu mainMenu = new Menu("Главное меню");
        Menu buyMenu = new Menu("Купить напиток");
        Menu addIngrids = new Menu("Добавить ингредиенты");

        mainMenu.add(new TransferMenuItem("Купить напиток", buyMenu));
        mainMenu.add(new TransferMenuItem("Добавить ингридиенты", addIngrids));
        mainMenu.add(new TakeMoneyMenuItem());
        mainMenu.add(new ClearMenuItem());
        mainMenu.add(new RemainMenuItem());
        mainMenu.add(new ExitMenuItem());

        for (int i = 0; i < drinks.Length; i++)
        {
            buyMenu.add(new BuyMenuItem(drinks[i]));
        }
        
        buyMenu.add(new TransferMenuItem("Назад", mainMenu));

        proga.add(mainMenu);
        proga.add(buyMenu);
        proga.setActiveMenu();

        Input input = new Input();

        while (!proga.isOver())
        {
            proga.activeMenu.print();
            Result result = input.get();
            if (result is Ok)
            {
                proga.goTo(((Ok)result).value);
            }
            else
            {
                result.print();
            }
        }
    }
}