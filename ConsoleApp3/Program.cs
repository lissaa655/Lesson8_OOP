namespace ConsoleApp3
{
    using System;

    class Program
    {
        static void Main()
        {
            // Введення дати народження
            Console.Write("Enter your birth date (yyyy-mm-dd): ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());

            DateTime today = DateTime.Today;

            // День народження в цьому році
            DateTime nextBirthday = new DateTime(today.Year, birthDate.Month, birthDate.Day);

            // Якщо вже пройшов — беремо наступний рік
            if (nextBirthday < today)
            {
                nextBirthday = new DateTime(today.Year + 1, birthDate.Month, birthDate.Day);
            }

            // Різниця в днях
            int daysLeft = (nextBirthday - today).Days;

            // Вивід результату
            Console.WriteLine($"Days until next birthday: {daysLeft}");

            Console.ReadKey();
        }
    }
}
