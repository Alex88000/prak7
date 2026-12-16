using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Practice07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        DemoSplit();
                        break;
                    case "2":
                        DemoAmount();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n=== Практична 7: розбір рядків ===");
            Console.WriteLine("1-розбір рядка на поля");
            Console.WriteLine("2-розбір грошової суми");
            Console.WriteLine("0-вихід");
            Console.Write("Ваш вибір: ");
        }
        static void DemoSplit()
        {
            Console.Write("Рядок: ");
            string line = Console.ReadLine() ?? "";
            Console.Write("Очікувана кількість полів: ");

            if (!int.TryParse(Console.ReadLine(), out int expected) || expected < 1)
            {
                Console.WriteLine("Потрібне натуральне число.");
                return;
            }

            if (TrySplitFields(line, expected, out string[] fields))
            {
                for (int i = 0; i < fields.Length; i++)
                {
                    Console.WriteLine($"  [{i}] «{fields[i]}»");
                }
            }
        }

        static void DemoAmount()
        {
            Console.Write("Сума: ");
            string text = Console.ReadLine() ?? "";

            if (TryParseAmount(text, out decimal amount))
            {
                Console.WriteLine($"Розпізнано: {amount:F2}");
            }
        }
        // Завдання 1: розбиває рядок за ';', обрізає пробіли, перевіряє кількість полів
        static bool TrySplitFields(string line, int expected, out string[] fields)
        {
            fields = new string[0];
            string[] parts = line.Split(';');

            if (parts.Length != expected)
            {
                Console.WriteLine($"Очікувалося полів: {expected}, отримано: {parts.Length}");
                return false;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            fields = parts;
            return true;
        }

        // Завдання 2: сума як 1250.00 або 1250,00; від'ємні значення відхиляються
        static bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0;
            string normalized = text.Trim().Replace(',', '.');

            if (!decimal.TryParse(normalized,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal value))
            {
                Console.WriteLine($"«{text}» — не є грошовою сумою");
                return false;
            }

            if (value < 0)
            {
                Console.WriteLine($"Сума {value} від'ємна");
                return false;
            }

            amount = value;
            return true;
        }
    }
}