using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PracticalWork
{
    //1
    class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль!");
                return 0;
            }
            return a / b;
        }
    }

    //2
    class ProgramConfig
    {
        public const string Version = "1.0";
        public const string Developer = "Иванов Иван";

        public static void PrintProgramInfo()
        {
            Console.WriteLine($"Версия программы: {Version}");
            Console.WriteLine($"Разработчик: {Developer}");
        }
    }

    //3
    class ObjectCounter
    {
        private static int count = 0;

        public ObjectCounter()
        {
            count++;
        }

        public static void PrintCount()
        {
            Console.WriteLine($"Создано объектов: {count}");
        }
    }

    //4
    class Book
    {
        private readonly string isbn;
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string isbn, string title, string author)
        {
            this.isbn = isbn;
            Title = title;
            Author = author;
        }

        public void PrintBookInfo()
        {
            Console.WriteLine($"ISBN: {isbn}");
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Автор: {Author}");
        }
    }

    //5
    class Settings
    {
        private static readonly string configFilePath;

        static Settings()
        {
            configFilePath = "C:\\ProgramData\\MyApp\\config.xml";
        }

        public static void PrintConfigPath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {configFilePath}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 1: Calculator ===");
            double a = 10;
            double b = 5;

            Console.WriteLine($"{a} + {b} = {Calculator.Add(a, b)}");
            Console.WriteLine($"{a} - {b} = {Calculator.Subtract(a, b)}");
            Console.WriteLine($"{a} * {b} = {Calculator.Multiply(a, b)}");
            Console.WriteLine($"{a} / {b} = {Calculator.Divide(a, b)}");
            Console.WriteLine($"{a} / 0 = {Calculator.Divide(a, 0)}");

            Console.WriteLine("\n=== Задание 2: ProgramConfig ===");
            ProgramConfig.PrintProgramInfo();

            Console.WriteLine("\n=== Задание 3: ObjectCounter ===");
            ObjectCounter.PrintCount();

            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();
            ObjectCounter obj3 = new ObjectCounter();

            ObjectCounter.PrintCount();

            Console.WriteLine("\n=== Задание 4: Book ===");
            Book book1 = new Book("978-5-699-12014-7", "Война и мир", "Лев Толстой");
            book1.PrintBookInfo();

            Book book2 = new Book("978-5-17-087885-0", "Преступление и наказание", "Фёдор Достоевский");
            book2.PrintBookInfo();

            Console.WriteLine("\n=== Задание 5: Settings ===");
            Settings.PrintConfigPath();

            Console.ReadLine();
        }
    }
}


