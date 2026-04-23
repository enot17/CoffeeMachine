public class Proga
{
    private Printer printer;
    public Menu activeMenu;
    public StateType state = StateType.main;
    public List<Menu> menus = new List<Menu>();

    public void add(Menu m)
    {
        menus.Add(m);
    }
    
    public void setActiveMenu()
    {
        activeMenu = menus[0];
    }

    public void goTo(int index)
    {
        MenuItem nextMenuItem = activeMenu.items[index-1];
    }

    public bool isOver()
    {
        return state == StateType.exit;
    }
    
}