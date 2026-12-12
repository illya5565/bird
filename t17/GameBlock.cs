
public class GameBlock : GameObject
{
    public int Width { get; set; }
    public int Height { get; set; }
    public byte DrawValue { get; set; }

    public GameBlock() : base()
    {
    }

    public GameBlock(int x, int y, int width, int height, byte drawValue) : base(x, y)
    {
        Width = width;
        Height = height;
        DrawValue = drawValue;
    }

    public void DrawOnGameBoard(GameBoard gameBoard)
    {
        int startX = Math.Max(0, X);
        int startY = Math.Max(0, Y);
        int endX = Math.Min(gameBoard.Width, X + Width);
        int endY = Math.Min(gameBoard.Height, Y + Height);

        int drawWidth = endX - startX;
        int drawHeight = endY - startY;

        if (drawWidth > 0 && drawHeight > 0)
        {
            gameBoard.SetReactangle(startX, startY, drawWidth, drawHeight, DrawValue);
        }
    }

    public void Move(int x)
    {
        X += x;
    }

    public new bool IsCollidingWith(GameObject gameObject)
    {
        return X < gameObject.X + 1 &&
            X + Width > gameObject.X &&
            Y < gameObject.Y + 2 &&
            Y + Height > gameObject.Y;
    }
}