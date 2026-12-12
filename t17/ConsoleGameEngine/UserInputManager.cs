using System;
using System.Collections.Generic;
using System.Threading;

public class UserInputManager
{
    private bool RunMonitorAndCleanerThread { get; set; } = false; // Прапорець для керування роботою потоків
    private Thread MonitorThread { get; set; } // Потік для моніторингу введення
    private Thread CleanerThread { get; set; } // Потік для очищення даних

    public List<ConsoleKeyAndTime> PressedKeys = new List<ConsoleKeyAndTime>(); // Список натиснутих клавіш

    // Метод, який перевіряє, чи натиснута певна клавіша за символьним значенням
    public bool IsKeyPressed(char key)
    {
        return IsKeyPressed(key);
    }

    // Метод, який перевіряє, чи натиснута певна клавіша за рядковим значенням
    public bool IsKeyPressed(string key)
    {
        bool result = false;

        // Перебір усіх натиснутих клавіш для перевірки співпадіння з введеним значенням
        for (int i = 0; i < PressedKeys.Count; i++)
        {
            if (PressedKeys[i].ConsoleKey.ToString() == key)
            {
                PressedKeys.RemoveAt(i); // Видалення клавіші зі списку
                result = true;
                break;
            }
        }

        return result;
    }

    // Метод для початку моніторингу натиснутих клавіш
    public void StartMonitoring()
    {
        RunMonitorAndCleanerThread = true;
        MonitorThread.Start(); // Запуск потоку моніторингу
        CleanerThread.Start(); // Запуск потоку очищення
    }

    // Метод для зупинки моніторингу натиснутих клавіш
    public void StopMonitoring()
    {
        RunMonitorAndCleanerThread = false;
    }

    // Функція потоку моніторингу
    public void MonitorThreadFunction()
    {
        while (RunMonitorAndCleanerThread)
        {
            ConsoleKey input = Console.ReadKey(true).Key; // Отримання натиснутої клавіші

            long timeNow = DateTime.Now.Ticks; // Отримання поточного часу

            bool alreadyInBuffer = false;
            int inBufferId = 0;

            // Перевірка наявності клавіші в буфері натиснутих клавіш
            for (int i = 0; i < PressedKeys.Count; i++)
            {
                if (!alreadyInBuffer && input == PressedKeys[i].ConsoleKey)
                {
                    alreadyInBuffer = true;
                    inBufferId = i;
                }
            }

            // Оновлення часу натискання клавіші або додавання нової клавіші в буфер
            if (alreadyInBuffer)
            {
                PressedKeys[inBufferId].PressTime = timeNow;
            }
            else
            {
                PressedKeys.Add(new ConsoleKeyAndTime(input, timeNow));
            }
        }
        Console.WriteLine("Кінець функції потоку моніторингу");
    }

    // Функція потоку очищення
    public void CleanerThreadFunction()
    {
        while (RunMonitorAndCleanerThread)
        {
            Thread.Sleep(10); // Пауза для ефективного використання ресурсів

            long timeNow = DateTime.Now.Ticks; // Отримання поточного часу

            // Перевірка часу натискання клавіш для їхнього видалення зі списку
            for (int i = 0; i < PressedKeys.Count; i++)
            {
                if (PressedKeys[i].PressTime + 5000000 < timeNow)
                {
                    PressedKeys.RemoveAt(i); // Видалення клавіші зі списку
                }
            }
        }
        Console.WriteLine("Кінець функції потоку очищення");
    }

    // Конструктор класу
    public UserInputManager()
    {
        MonitorThread = new Thread(() => MonitorThreadFunction()); // Ініціалізація потоку моніторингу
        CleanerThread = new Thread(() => CleanerThreadFunction()); // Ініціалізація потоку очищення
    }
}

// Клас, що представляє натиснуту клавішу і час натискання
public class ConsoleKeyAndTime
{
    public ConsoleKey ConsoleKey { get; set; } // Клавіша консолі
    public long PressTime { get; set; } // Час натискання клавіші

    // Конструктор класу
    public ConsoleKeyAndTime(ConsoleKey consoleKey, long pressTime)
    {
        ConsoleKey = consoleKey;
        PressTime = pressTime;
    }
}
