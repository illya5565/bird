// Клас, який представляє ігровий об'єкт
public class GameObject
{
    public int X { get; set; } = 0;  // Позиція по осі X
    public int Y { get; set; } = 0;  // Позиція по осі Y

    // Віртуальний метод, що перевіряє колізію з іншим об'єктом
    public virtual bool IsCollidingWith(GameObject gameObject)
    {
        bool result = gameObject.X == X && gameObject.Y == Y; // Перевірка на співпадіння позицій
        return result;
    }

    // Конструктор без параметрів, встановлює початкові значення позиції
    public GameObject()
    {
        X = 0;
        Y = 0;
    }

    // Конструктор з параметрами, встановлює позицію за заданими координатами
    public GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }
}