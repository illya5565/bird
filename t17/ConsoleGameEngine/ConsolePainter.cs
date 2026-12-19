using System;
using System.Collections.Generic;

public class ConsolePainter
{
    public ConsoleColor[] DrawColors;
    public ConsoleColor BorderColor = ConsoleColor.White;
    public ConsoleColor TextColor = ConsoleColor.White;

    public List<string[]> TextDataToDraw = new List<string[]>();

    public char[] DrawChars;

    private byte LastColorId = 255;

    private bool TrySetCursorSafe(int left, int top)
    {
        if (left < 0 || top < 0 || left >= Console.BufferWidth || top >= Console.BufferHeight)
        {
            return false;
        }

        Console.SetCursorPosition(left, top);
        return true;
    }

    private void RestoreLastColor()
    {
        if (DrawColors != null && DrawColors.Length > 0 && LastColorId < DrawColors.Length)
        {
            Console.ForegroundColor = DrawColors[LastColorId];
        }
    }

    private void DrawTextData(int startX, int startY)
    {
        Console.ForegroundColor = TextColor;

        for (int i = 0; i < TextDataToDraw.Count; i++)
        {
            string textToDraw = $"[{TextDataToDraw[i][0]}] is [{TextDataToDraw[i][1]}]";

            if (TrySetCursorSafe(startX, startY + i))
            {
                int maxLen = Math.Max(0, Console.BufferWidth - startX - 1);
                int clearLen = Math.Min(maxLen, textToDraw.Length + 5);
                if (clearLen > 0)
                {
                    Console.Write(new string(' ', clearLen));
                }
            }

            if (TrySetCursorSafe(startX, startY + i))
            {
                int maxLen = Math.Max(1, Console.BufferWidth - startX - 1);
                string visible = textToDraw.Length > maxLen ? textToDraw.Substring(0, maxLen) : textToDraw;
                Console.Write(visible);
            }
        }

        RestoreLastColor();
    }

    private void DrawBordersForMatrix(byte[,] matrix)
    {
        int height = matrix.GetLength(0);
        int width = matrix.GetLength(1);
        int cellW = 2;
        string wallBlock = new string('█', cellW);
        int totalBlocksWidth = width + 2;

        Console.ForegroundColor = BorderColor;
        LastColorId = 255;

        if (TrySetCursorSafe(0, 0))
        {
            string topLine = string.Concat(System.Linq.Enumerable.Repeat(wallBlock, totalBlocksWidth));
            Console.Write(topLine);
        }

        if (TrySetCursorSafe(0, height + 1))
        {
            string bottomLine = string.Concat(System.Linq.Enumerable.Repeat(wallBlock, totalBlocksWidth));
            Console.Write(bottomLine);
        }

        int rightBorderX = cellW + width * cellW;
        for (int y = 1; y <= height; y++)
        {
            if (TrySetCursorSafe(0, y))
            {
                Console.Write(wallBlock);
            }

            if (TrySetCursorSafe(rightBorderX, y))
            {
                Console.Write(wallBlock);
            }
        }

        RestoreLastColor();
    }

private void DrawByteMatrixToConsoleCore(byte[,] matrix, int startX, int startY)
{
    int height = matrix.GetLength(0);
    int width = matrix.GetLength(1);

    LastColorId = 255;

    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            byte matrixElemId = matrix[y, x];

            if (matrixElemId != LastColorId)
            {
                LastColorId = matrixElemId;
                if (DrawColors != null && matrixElemId < DrawColors.Length)
                {
                    Console.ForegroundColor = DrawColors[matrixElemId];
                }
            }

            if (TrySetCursorSafe(x * 2 + startX, y + startY))
            {
                Console.Write(new string(DrawChars[matrixElemId], 2));
            }
        }
    }

    if (TextDataToDraw.Count > 0)
    {
        DrawTextData(0, height + startY + 1);
    }
}

public void DrawByteMatrixToConsole(byte[,] matrix)
{
    DrawByteMatrixToConsoleCore(matrix, 0, 0);
}

public void DrawByteMatrixToConsole(byte[,] matrix, bool drawBorders)
{
    if (drawBorders)
    {
        DrawByteMatrixToConsoleCore(matrix, 2, 1);
        DrawBordersForMatrix(matrix);
    }
    else
    {
        DrawByteMatrixToConsole(matrix);
    }
}

    public ConsolePainter(ConsoleColor[] drawColors, char[] drawChars)
    {
        SetConsoleDefault();

        DrawColors = drawColors;
        DrawChars = drawChars;
    }

    public ConsolePainter()
    {
        SetConsoleDefault();

        DrawColors = GetDefaultDrawColors();
        DrawChars = GetDefaultDrawChars();
    }

    private static ConsoleColor[] GetDefaultDrawColors()
    {
        ConsoleColor[] result = new ConsoleColor[256]; //from 0 to 255

        FillArrayWithValue(result, ConsoleColor.Red);

        result[0] = ConsoleColor.White;
        result[1] = ConsoleColor.DarkBlue;
        result[2] = ConsoleColor.DarkGreen;
        result[3] = ConsoleColor.DarkCyan;
        result[4] = ConsoleColor.DarkMagenta;
        result[5] = ConsoleColor.DarkRed;
        result[6] = ConsoleColor.DarkYellow;
        result[7] = ConsoleColor.Blue;
        result[8] = ConsoleColor.Green;
        result[9] = ConsoleColor.Cyan;
        result[10] = ConsoleColor.Magenta;
        result[11] = ConsoleColor.Red;
        result[12] = ConsoleColor.Yellow;
        result[13] = ConsoleColor.White;
        result[14] = ConsoleColor.Gray;
        result[15] = ConsoleColor.DarkGray;
        result[16] = ConsoleColor.Black;
        result[17] = ConsoleColor.DarkBlue;
        result[18] = ConsoleColor.DarkGreen;
        result[19] = ConsoleColor.DarkCyan;
        result[20] = ConsoleColor.DarkMagenta;
        result[21] = ConsoleColor.DarkRed;
        result[22] = ConsoleColor.DarkYellow;
        result[23] = ConsoleColor.Blue;
        result[24] = ConsoleColor.Green;
        result[25] = ConsoleColor.Cyan;

        return result;
    }

    private static char[] GetDefaultDrawChars()
    {
        char[] result = new char[256]; //from 0 to 255

        FillArrayWithValue(result, '█');

        result[0] = '?';
        result[1] = '█';
        result[2] = '▓';
        result[3] = '▒';
        result[4] = '░';
        result[5] = 'X';
        result[6] = '@';
        result[7] = '#';
        result[8] = '$';
        result[9] = '%';
        result[10] = '&';
        result[11] = '*';
        result[12] = '+';
        result[13] = '-';
        result[14] = '=';
        result[15] = '.';
        result[16] = '/';
        result[17] = '0';
        result[18] = '1';
        result[19] = '2';
        result[20] = '3';
        result[21] = '4';
        result[22] = '5';
        result[23] = '6';
        result[24] = '7';
        result[25] = '8';

        return result;
    }

    private static void FillArrayWithValue<T>(T[] arr, T fillerValue) where T : struct
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = fillerValue;
        }
    }

    private static void SetConsoleDefault()
    {
        Console.Clear();
        Console.CursorVisible = false;
    }

    public void EndDrawing()
    {
        Console.CursorVisible = true;
    }
}