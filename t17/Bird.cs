
public class Bird : GamePlayer
{
    public int FallInterval { get; set; } = 5;

    public Bird() : base()
    {
    }

    public Bird(int x, int y) : base(x, y)
    {
    }

    public override void Control(UserInputManager userInputManager, GameBoard gameBoard)
    {
        if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.Spacebar)
        {
            if (Y > 0)
            {
                Y--;
            }
        }
    }

    public void OneTick(GameBoard gameBoard)
    {
        base.OneTick();
        if (TickCounter % FallInterval == 0 && Y + 1 < gameBoard.Height - 1)
        {
            Y++;
        }
    }
}