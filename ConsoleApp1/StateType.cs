public enum StateType
{
    main,
    chooseDrink,
    addIngrids,
    takeMoney,
    clean,
    remain,
    exit,
    
    error,
    buyDrink,
}


public static class StateTypeExtension
{
    extension(StateType s)
    {
        public (int, int) getIndex()
        {
            return (0, 0);
        }

        public void switchState(StateType s2)
        {
            s = s2;
        }
    }
}