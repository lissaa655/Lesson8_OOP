namespace ConsoleApp1
{
    using System;

    // Перелік кольорів
    enum Colors
    {
        Red = 1,
        Green,
        Yellow,
        Blue,
        Cyan,
        White
    }

    // Статичний клас
    static class Printer
    {
        public static void Print(string stroka, int color)
        {
            // перетворюємо int у ConsoleColor
            ConsoleColor selectedColor = (ConsoleColor)color;

            // встановлюємо колір
            Console.ForegroundColor = selectedColor;

            // виводимо текст
            Console.WriteLine(stroka);

            // повертаємо стандартний колір
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main()
        {
            // Введення рядка
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            // Вивід доступних кольорів
            Console.WriteLine("\nChoose color:");
            foreach (var color in Enum.GetValues(typeof(Colors)))
            {
                Console.WriteLine($"{(int)color} - {color}");
            }

            // Вибір кольору
            Console.Write("Enter number: ");
            int choice = int.Parse(Console.ReadLine());

            // Виклик методу
            Printer.Print(text, choice);

            Console.ReadKey();
        }
    }
}
