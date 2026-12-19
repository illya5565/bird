public class Bird : GameObject
{
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
    public byte DrawValue { get; set; } = 2;

    public int FallInterval { get; set; } = 2;

    private int _tickCounter;
    private int _fallCount;

    public Bird(int x, int y, byte drawValue = 2)
    {
        X = x;
        Y = y;
        DrawValue = drawValue;
    }

    public void Jump(int presses = 1)
    {
        // якшо за один тік нажати декілька разів пробел то буде вищий стрибок
        int step = Math.Clamp(presses, 1, 3);
        Y = Math.Max(0, Y - step);
        //

        _fallCount = 0;
        _tickCounter = 0;
    }
    // код який рахує тіки і відповідає за наростання падіння
    public void OneTick(GameBoard board)
    {
        _tickCounter++;
        if (_tickCounter < FallInterval)
        {
            return;
        }

        _tickCounter = 0;

        int fallStep = 1 + (_fallCount / 2);
        Y += fallStep;
        _fallCount++;

        if (Y > board.Height - Height)
        {
            Y = board.Height - Height;
        }
    }
    //
}