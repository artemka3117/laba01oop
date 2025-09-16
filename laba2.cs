using System;

namespace SimpleProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ласкаво просимо до простої програми!");
            
            // Запитуємо ім'я користувача
            Console.Write("Введіть ваше ім'я: ");
            string name = Console.ReadLine();
            
            // Запитуємо вік
            Console.Write("Введіть ваш вік: ");
            int age = Convert.ToInt32(Console.ReadLine());
            
            // Виводимо привітання та інформацію
            Console.WriteLine($"\nПривіт, {name}!");
            Console.WriteLine($"Вам {age} років.");
            
            if (age < 18)
            {
                Console.WriteLine("Ви ще молоді!");
            }
            else
            {
                Console.WriteLine("Ви вже дорослі!");
            }
            //прикольчик
            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}
