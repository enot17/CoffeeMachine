public class Program
{
    public static void Main()
    {
        CoffeeMachine cf = new CoffeeMachine(400, 540, 120, 10, 550);
        Drink[] drinks =
        [
            new("Эспрессо", 16, 250, 4),
            new("Капучино", 12, 200, 6, 100),
            new("Латте", 20, 350, 7, 75)
        ];

        Proga proga = new Proga();

        Action buyDrinkAction = d => cf.buyDrink(d);
        ChangeState changeState = delegate(StateType s) { proga.state = s; };

        Menu mainMenu = new Menu("Главное меню");
        Menu buyMenu = new Menu("Купить напиток");

        TransferMenuItem buyDrinkItem = new TransferMenuItem("Купить напиток");
        buyDrinkItem.link(buyMenu);
        mainMenu.add(buyDrinkItem);
        mainMenu.add(new MenuItem("Добавить ингридиенты"));
        mainMenu.add(new MenuItem("Забрать деньги"));
        mainMenu.add(new MenuItem("Почистить"));
        mainMenu.add(new MenuItem("Остаток"));
        mainMenu.add(new ExitMenuItem());

        for (int i = 0; i < drinks.Length; i++)
        {
            buyMenu.add(new ActionMenuItem(drinks[i].name, buyDrinkAction));
        }

        TransferMenuItem backToMainItem = new TransferMenuItem("Назад");
        backToMainItem.link(mainMenu);
        
        buyMenu.add(backToMainItem);

        proga.add(mainMenu);
        proga.add(buyMenu);

        Input input = new Input();

        proga.go();
    }
}