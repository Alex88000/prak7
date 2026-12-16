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
                    case "3":
                        DemoDate();
                        break;
                    case "4":
                        ReportErrors(Path.Combine(AppContext.BaseDirectory, "marks.txt"));
                        break;
                    case "5":
                        ProcessMeters();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        break;
                }
            }
        }
        static bool IsEightDigits(string text)
        {
            if (text.Length != 8) return false;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }

            return true;
        }

        // Розбір і повна перевірка рядка: null — коректний, інакше причина відхилення
        static string? ParseMeterLine(string line, out string account, out string address,
                                      out DateTime date, out int previous, out int current)
        {
            account = "";
            address = "";
            date = DateTime.MinValue;
            previous = 0;
            current = 0;

            string[] parts = line.Split(';');

            if (parts.Length != 5)
            {
                return $"очікувалося 5 полів, отримано {parts.Length}";
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            if (!IsEightDigits(parts[0]))
            {
                return $"рахунок «{parts[0]}» має складатися з 8 цифр";
            }

            if (parts[1].Length == 0)
            {
                return "адреса не вказана";
            }

            if (!DateTime.TryParseExact(parts[2], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime d))
            {
                return $"«{parts[2]}» — не дата у форматі dd.MM.yyyy";
            }

            if (d > DateTime.Today)
            {
                return $"дата {d:dd.MM.yyyy} ще не настала";
            }

            if (!int.TryParse(parts[3], out int prev))
            {
                return $"попередній показник «{parts[3]}» — не ціле число";
            }

            if (!int.TryParse(parts[4], out int curr))
            {
                return $"поточний показник «{parts[4]}» — не ціле число";
            }

            if (prev < 0 || curr < 0)
            {
                return "показники не можуть бути від'ємними";
            }

            if (curr < prev)
            {
                return $"поточний ({curr}) менший за попередній ({prev})";
            }

            account = parts[0];
            address = parts[1];
            date = d;
            previous = prev;
            current = curr;
            return null;
        }

        // Завдання 5
        static void ProcessMeters()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "meters.txt");
            string errPath = Path.Combine(AppContext.BaseDirectory, "meters_errors.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл meters.txt не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            string[] accounts = new string[lines.Length];
            string[] addresses = new string[lines.Length];
            DateTime[] dates = new DateTime[lines.Length];
            int[] usage = new int[lines.Length];
            int count = 0;
            int rejected = 0;
            long total = 0;

            using (StreamWriter errors = new StreamWriter(errPath, false, Encoding.UTF8))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;

                    string? reason = ParseMeterLine(lines[i], out string account, out string address,
                                                    out DateTime date, out int prev, out int curr);

                    if (reason != null)
                    {
                        rejected++;
                        errors.WriteLine($"Рядок {i + 1}: {lines[i]} -> {reason}");
                    }
                    else
                    {
                        accounts[count] = account;
                        addresses[count] = address;
                        dates[count] = date;
                        usage[count] = curr - prev;
                        total += usage[count];
                        count++;
                    }
                }
            }

            Console.WriteLine($"Прийнято: {count}, відхилено: {rejected}.");
            Console.WriteLine($"Помилки збережено у {errPath}");

            if (count == 0)
            {
                Console.WriteLine("Коректних записів немає, підсумки порахувати неможливо.");
                return;
            }

            int maxIndex = 0;
            for (int k = 1; k < count; k++)
            {
                if (usage[k] > usage[maxIndex]) maxIndex = k;
            }

            Console.WriteLine($"Загальна витрата: {total}");
            Console.WriteLine($"Найбільша витрата: {usage[maxIndex]} — {addresses[maxIndex]}");
        }
        // Повертає текст помилки або null, якщо дата коректна
        static string? DateError(string text, out DateTime date)
        {
            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
            {
                // Форма dd.MM.yyyy є, а розібратися не вдалося — такої дати не існує
                if (text.Length == 10 && text[2] == '.' && text[5] == '.')
                {
                    return $"дати {text} не існує";
                }
                return $"«{text}» — не дата у форматі dd.MM.yyyy";
            }

            if (date > DateTime.Today)
            {
                return $"дата {date:dd.MM.yyyy} ще не настала";
            }

            if (date.Year < 2020)
            {
                return $"дата {date:dd.MM.yyyy} старша за 2020 рік";
            }

            return null;
        }

        // Завдання 3
        static bool ValidateDate(string text, out DateTime date)
        {
            string? error = DateError(text, out date);

            if (error != null)
            {
                Console.WriteLine(error);
                return false;
            }

            return true;
        }

        // Повна перевірка рядка журналу: null — рядок коректний, інакше причина
        static string? CheckMarksLine(string line)
        {
            string[] parts = line.Split(';');

            if (parts.Length != 4)
            {
                return $"очікувалося 4 поля, отримано {parts.Length}";
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            if (parts[0].Length == 0)
            {
                return "прізвище не вказане";
            }

            if (!int.TryParse(parts[1], out int work) || work < 1 || work > 17)
            {
                return $"«{parts[1]}» — некоректний номер роботи";
            }

            string? dateError = DateError(parts[2], out DateTime date);
            if (dateError != null)
            {
                return dateError;
            }

            if (!int.TryParse(parts[3], out int mark))
            {
                return $"«{parts[3]}» — не число";
            }

            if (mark < 0 || mark > 5)
            {
                return $"оцінка {mark} поза межами 0–5";
            }

            return null;
        }

        static string Shorten(string text, int max)
        {
            return text.Length <= max ? text : text.Substring(0, max - 3) + "...";
        }

        // Завдання 4
        static void ReportErrors(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            int[] errNumbers = new int[lines.Length];
            string[] errTexts = new string[lines.Length];
            string[] errReasons = new string[lines.Length];
            int errCount = 0;
            int read = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;   // порожній рядок не рахуємо

                read++;
                string? reason = CheckMarksLine(lines[i]);

                if (reason != null)
                {
                    errNumbers[errCount] = i + 1;             // нумерація від 1, як у редакторі
                    errTexts[errCount] = Shorten(lines[i], 40);
                    errReasons[errCount] = reason;
                    errCount++;
                }
            }

            Console.WriteLine($"\n{"Рядок",-7}{"Текст",-42}Причина");
            Console.WriteLine(new string('-', 90));

            for (int k = 0; k < errCount; k++)
            {
                Console.WriteLine($"{errNumbers[k],-7}{errTexts[k],-42}{errReasons[k]}");
            }

            Console.WriteLine($"\nПрочитано {read}, коректних {read - errCount}, відхилено {errCount}.");
        }

        static void DemoDate()
        {
            Console.Write("Дата (dd.MM.yyyy): ");
            string text = (Console.ReadLine() ?? "").Trim();

            if (ValidateDate(text, out DateTime date))
            {
                Console.WriteLine($"Дата коректна: {date:dd.MM.yyyy}");
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n=== Практична 7: розбір рядків ===");
            Console.WriteLine("1-розбір рядка на поля");
            Console.WriteLine("2-розбір грошової суми");
            Console.WriteLine("3-перевірка дати");
            Console.WriteLine("4-звіт про биті рядки marks.txt");
            Console.WriteLine("5-прийом показників лічильників");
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