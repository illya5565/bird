namespace t17;

internal class Program
{
    static void Main()
    {
        var board = new GameBoard(30, 20);
        var painter = new ConsolePainter();

        painter.BorderColor = ConsoleColor.Cyan;

        painter.DrawChars[0] = ' ';
        painter.DrawColors[0] = ConsoleColor.Black;

        painter.DrawChars[1] = '█';
        painter.DrawColors[1] = ConsoleColor.Green;

        painter.DrawChars[2] = '+';
        painter.DrawColors[2] = ConsoleColor.Yellow;

        var input = new UserInputManager();
        var bird = new Bird(8, 10);
        var rng = new Random();

        int gapHeight = 6;
        int minGapTopY = 2;
        int maxGapTopY = Math.Max(minGapTopY, board.Height - gapHeight - 2);

        var pair = new BlockPair(25, 2, rng.Next(minGapTopY, maxGapTopY + 1), gapHeight, board.Height, 1);

        var pairs = new List<BlockPair>();
        bool autoSpawn = false;
        int spawnSpacing = 10;
        int prevGapTopY = rng.Next(minGapTopY, maxGapTopY + 1);

        bool isGameOver = false;
        int score = 0;

        while (!isGameOver)
        {
            if (!autoSpawn)
            {
                pair.Move(-1);

                if (pair.X + pair.Width == bird.X)
                {
                    score++;
                }

                if (pair.IsCollidingWith(bird))
                {
                    isGameOver = true;
                }
            }

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true).Key;

                if (key == ConsoleKey.Q)
                {
                    isGameOver = true;
                }
                else if (key == ConsoleKey.Spacebar && bird.Y > 0)
                {
                    bird.Y--;
                }
                else if (key == ConsoleKey.R)
                {
                    int targetX = bird.X + 10;
                    int newGapTopY = rng.Next(minGapTopY, maxGapTopY + 1);
                    pair = new BlockPair(targetX, pair.Width, newGapTopY, gapHeight, board.Height, 1);
                }
                else if (key == ConsoleKey.W)
                {
                    int targetX = bird.X + 20;
                    int newGapTopY = rng.Next(minGapTopY, maxGapTopY + 1);
                    pair = new BlockPair(targetX, pair.Width, newGapTopY, gapHeight, board.Height, 1);
                }
                else if (key == ConsoleKey.T)
                {
                    autoSpawn = !autoSpawn;

                    if (autoSpawn && pairs.Count == 0)
                    {
                        pairs.Add(new BlockPair(board.Width - 2, 2, prevGapTopY, gapHeight, board.Height, 1));
                    }
                }
            }

            bird.OneTick(board);



            // складний код
            if (autoSpawn)
            {
                if (pairs.Count == 0 || pairs[^1].X <= board.Width - spawnSpacing)
                {
                    int offset = rng.Next(-4, 5);
                    prevGapTopY = Math.Clamp(prevGapTopY + offset, minGapTopY, maxGapTopY);
                    pairs.Add(new BlockPair(board.Width - 2, 2, prevGapTopY, gapHeight, board.Height, 1));
                }

                for (int i = pairs.Count - 1; i >= 0; i--)
                {
                    var p = pairs[i];
                    p.Move(-1);

                    if (p.X + p.Width == bird.X)
                    {
                        score++;
                    }

                    if (p.IsCollidingWith(bird))
                    {
                        isGameOver = true;
                    }

                    if (p.X + p.Width < 0)
                    {
                        pairs.RemoveAt(i);
                    }
                }
            }

            board.ClearMatrix();

            if (!autoSpawn)
            {
                pair.DrawOnGameBoard(board);
            }
            else
            {
                foreach (var p in pairs)
                {
                    p.DrawOnGameBoard(board);
                }
            }

            if (bird.X >= 0 && bird.X < board.Width)
            {
                if (bird.Y >= 0 && bird.Y < board.Height)
                {
                    board.Matrix[bird.Y, bird.X] = 2;
                }

                if (bird.Y + 1 >= 0 && bird.Y + 1 < board.Height)
                {
                    board.Matrix[bird.Y + 1, bird.X] = 2;
                }
            }
            //



            painter.DrawByteMatrixToConsole(board.Matrix, true);

            Console.SetCursorPosition(0, board.Height + 2);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Score: {score}");
            Console.ResetColor();

            Thread.Sleep(80);
        }

        painter.EndDrawing();
        Console.SetCursorPosition(0, board.Height + 2);
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Score: {score}");

        Console.SetCursorPosition(0, board.Height + 4);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("GAME OVER");
        Console.ResetColor();
    }
}