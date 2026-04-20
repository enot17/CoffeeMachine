
public class Proga
{
    public StateType state = StateType.main;
    public List<Menu> menus = new List<Menu>();

    public void add(Menu m)
    {
        menus.Add(m);
    }
    
    public void go()
    {
        menus[0].print();
    }

    public bool isOver()
    {
        return state == StateType.exit;
    }
}