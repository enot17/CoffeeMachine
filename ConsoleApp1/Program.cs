 


public class Program
{
    public static void Main()
    {
        Proga proga = new Proga();
        Logic logic = new Logic();
        
        Menu mainMenu = new Menu("Главное меню");
        Menu buyMenu = new Menu("Купить напиток");
        Menu addIngrids = new Menu("Добавить ингредиенты");
        
        mainMenu.add(new TransferMenuItem("Купить напиток",buyMenu));
        mainMenu.add(new TransferMenuItem("Добавить ингридиенты",addIngrids));
        mainMenu.add(new ActionMenuItem("Забрать деньги",logic.takeMoney));
        mainMenu.add(new ActionMenuItem("Почистить",logic.clear));
        mainMenu.add(new ActionMenuItem("Посмотреть остаток", logic.remain));
        mainMenu.add(new ExitMenuItem());

        for (int i = 0; i < logic.drinks.Length; i++)
        {
            buyMenu.add(new ActionArrayMenuItem(logic.drinks[i].name,i,logic.buy));
        }
        buyMenu.add(new TransferMenuItem("Назад",mainMenu));
        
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