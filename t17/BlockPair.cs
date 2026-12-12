
public class BlockPair
{
    public GameBlock TopBlock { get; private set; }
    public GameBlock BottomBlock { get; private set; }
    public int X { get; private set; }
    public int Width { get; private set; }

    public BlockPair(int x, int width, int gapTopY, int gapHeight, int boardHeight, byte drawValue)
    {
        X = x;
        Width = width;

        int topHeight = Math.Max(0, gapTopY);
        int bottomY = Math.Min(boardHeight, gapTopY + gapHeight);
        int bottomHeight = Math.Max(0, boardHeight - bottomY);

        TopBlock = new GameBlock(X, 0, Width, topHeight, drawValue);
        BottomBlock = new GameBlock(X, bottomY, Width, bottomHeight, drawValue);
    }

    public void Move(int dx)
    {
        X += dx;
        TopBlock.X = X;
        BottomBlock.X = X;
    }

    public void DrawOnGameBoard(GameBoard gameBoard)
    {
        DrawBlockSafe(TopBlock, gameBoard);
        DrawBlockSafe(BottomBlock, gameBoard);
    }

    public bool IsCollidingWith(GameObject gameObject)
    {
        return TopBlock.IsCollidingWith(gameObject) || BottomBlock.IsCollidingWith(gameObject);
    }

    private static void DrawBlockSafe(GameBlock block, GameBoard gameBoard)
    {
        int startX = Math.Max(0, block.X);
        int startY = Math.Max(0, block.Y);
        int endX = Math.Min(gameBoard.Width, block.X + block.Width);
        int endY = Math.Min(gameBoard.Height, block.Y + block.Height);

        int drawWidth = endX - startX;
        int drawHeight = endY - startY;

        if (drawWidth > 0 && drawHeight > 0)
        {
            gameBoard.SetReactangle(startX, startY, drawWidth, drawHeight, block.DrawValue);
        }
    }
}