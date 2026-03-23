namespace ConsoleApp2
{
    using System;

    // Перелік посад (значення = норма годин на місяць)
    enum Post
    {
        Manager = 160,
        Developer = 180,
        Designer = 170,
        Tester = 165
    }

    // Клас Accountant
    class Accountant
    {
        // Метод перевірки премії
        public bool AskForBonus(Post worker, int hours)
        {
            int requiredHours = (int)worker;

            if (hours > requiredHours)
                return true;
            else
                return false;
        }
    }

    class Program
    {
        static void Main()
        {
            Accountant acc = new Accountant();

            // Вибір посади
            Console.WriteLine("Choose position:");
            foreach (var p in Enum.GetValues(typeof(Post)))
            {
                Console.WriteLine($"{(int)p} - {p}");
            }

            Console.Write("Enter position (hours value): ");
            int choice = int.Parse(Console.ReadLine());

            Post selectedPost = (Post)choice;

            // Введення відпрацьованих годин
            Console.Write("Enter worked hours: ");
            int workedHours = int.Parse(Console.ReadLine());

            // Перевірка премії
            bool bonus = acc.AskForBonus(selectedPost, workedHours);

            if (bonus)
                Console.WriteLine("Employee gets BONUS ✅");
            else
                Console.WriteLine("No bonus ❌");

            Console.ReadKey();
        }
    }
}
