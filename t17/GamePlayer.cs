public class GamePlayer : GameObject
{
    public int TickCounter { get; set; }
    public int MaxTick { get; set; } = 2;

    public GamePlayer() : base()
    {
    }

    public GamePlayer(int x, int y) : base(x, y)
    {
    }

    public virtual void Control(UserInputManager userInputManager, GameBoard gameBoard)
    {
    }

    public virtual void OneTick()
    {
        TickCounter++;
        if (TickCounter >= MaxTick)
        {
            TickCounter = 0;
        }
    }
}