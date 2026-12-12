// Клас, що представляє ігрову дошку
public class GameBoard
{
    public int Width { get; set; }   // Ширина ігрової дошки
    public int Height { get; set; }  // Висота ігрової дошки

    public byte[,] Matrix { get; set; }  // Матриця для зберігання значень на дошці

    // Метод для встановлення прямокутника з певним значенням на дошці
    public void SetReactangle(int x, int y, int width, int height, byte value)
    {
        for (int iY = y; iY < y + height; iY++)
        {
            for (int iX = x; iX < x + width; iX++)
            {
                Matrix[iY, iX] = value; // Встановлення значення у відповідних координатах матриці
            }
        }
    }

    // Метод для очищення матриці (заповнення нулями)
    public void ClearMatrix()
    {
        FillArray<byte>(Matrix, 0); // Заповнення матриці нулями
    }

    // Конструктор, що ініціалізує ігрову дошку з вказаною шириною та висотою
    public GameBoard(int width, int height)
    {
        Width = width;
        Height = height;

        Matrix = new byte[Height, Width]; // Створення матриці заданого розміру
    }

    // Статичний метод для заповнення двовимірного масиву певним значенням
    public static void FillArray<T>(T[,] array, T value)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                array[i, j] = value; // Заповнення масиву певним значенням
            }
        }
    }
}
