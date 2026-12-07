using System;
using System.Text;

namespace FitnessClubApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            // Головний цикл повертає користувача до меню після кожної дії.
            while (running)
            {
                ShowMenu();
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowSubscriptionCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowMonthlyPriceTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Фітнес-клуб ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — таблиця вартості абонемента за тривалістю");
            Console.WriteLine("3 — таблиця вартості за місяцями й типами абонементів");
            Console.WriteLine("0 — вихід");
        }

        // Довідка містить тему, сутність, її поля та підсумок для теми №3.
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Фітнес-клуб.");
            Console.WriteLine("Головна сутність: абонемент.");
            Console.WriteLine("Поля абонемента:");
            Console.WriteLine("- int номер — номер призначає програма;");
            Console.WriteLine("- string прізвище клієнта;");
            Console.WriteLine("- int код типу абонемента — посилання на довідник;");
            Console.WriteLine("- DateTime дата початку;");
            Console.WriteLine("- int кількість місяців;");
            Console.WriteLine("- double ціна;");
            Console.WriteLine("- bool чи активний.");
            Console.WriteLine("Підсумкова величина: абонементи, що завершуються протягом тижня.");
        }

        // Показуємо ціну для різної тривалості та перевіряємо межі й крок.
        static void ShowSubscriptionCostTable()
        {
            Console.Write("Початок проміжку в місяцях (наприклад, 1): ");
            double from;
            if (!TryReadDouble(out from))
            {
                Console.WriteLine("Помилка: введіть числове значення. Повернення до меню.");
                return;
            }

            Console.Write("Кінець проміжку в місяцях (наприклад, 5): ");
            double to;
            if (!TryReadDouble(out to))
            {
                Console.WriteLine("Помилка: введіть числове значення. Повернення до меню.");
                return;
            }

            Console.Write("Крок (наприклад, 0,5): ");
            double step;
            if (!TryReadDouble(out step))
            {
                Console.WriteLine("Помилка: введіть числове значення. Повернення до меню.");
                return;
            }

            if (step == 0)
            {
                Console.WriteLine("Помилка: крок не може дорівнювати нулю. Повернення до меню.");
                return;
            }

            if ((to - from) * step < 0)
            {
                Console.WriteLine("Помилка: знак кроку не відповідає напрямку проміжку.");
                return;
            }

            double intervals = Math.Abs((to - from) / step);
            if (intervals < 7 - 1e-9 || intervals > 999)
            {
                Console.WriteLine("Помилка: задайте проміжок щонайменше на 8 рядків і не більше ніж на 1000.");
                return;
            }

            Console.Write("Введіть ціну абонемента за місяць у гривнях: ");
            double monthlyPrice;
            if (!TryReadDouble(out monthlyPrice) || monthlyPrice <= 0)
            {
                Console.WriteLine("Помилка: введіть додатну числову ціну. Повернення до меню.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Знижка 5% діє для абонементів від 3 місяців.");
            Console.WriteLine("{0,10}{1,22}{2,24}", "Місяців", "Без знижки, грн", "Зі знижкою, грн");

            if (step > 0)
            {
                for (double months = from; months <= to + 1e-9; months += step)
                {
                    PrintCostRow(months, monthlyPrice);
                }
            }
            else
            {
                for (double months = from; months >= to - 1e-9; months += step)
                {
                    PrintCostRow(months, monthlyPrice);
                }
            }
        }using System;
using System.Text;

namespace FitnessClubApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowPriceTable(); Pause(); break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Фітнес-клуб ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — таблиця вартості абонемента");
            Console.WriteLine("3 — таблиця за місяцями й типами абонементів");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Показує тему проєкту, головну сутність і її поля.
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Фітнес-клуб.");
            Console.WriteLine("Головна сутність: абонемент.");
            Console.WriteLine("Поля абонемента:");
            Console.WriteLine("- int номер — призначає програма;");
            Console.WriteLine("- string прізвище клієнта;");
            Console.WriteLine("- int код типу абонемента — з довідника;");
            Console.WriteLine("- DateTime дата початку;");
            Console.WriteLine("- int кількість місяців;");
            Console.WriteLine("- double ціна;");
            Console.WriteLine("- bool чи активний.");
            Console.WriteLine("Підсумкова величина: абонементи, строк яких закінчується протягом тижня.");
        }

        // Зчитує межі й крок та передає їх методу табулювання.
        static void ShowCostTable()
        {
            double from;
            double to;
            double step;
            double intervals;

            while (true)
            {
                from = ReadDouble("Початок проміжку в місяцях: ", 1, 1000);
                to = ReadDouble("Кінець проміжку в місяцях: ", from, 1000);
                step = ReadDouble("Крок (наприклад, 0,5): ", 0.01, 100);
                intervals = (to - from) / step;

                if (intervals >= 7 && intervals <= 999)
                {
                    break;
                }

                Console.WriteLine("Потрібно щонайменше 8 рядків. Введіть межі та крок ще раз.");
            }

            Console.WriteLine("Місячна ціна для прикладу: 1000 грн.");
            PrintCostTable(from, to, step);
        }

        // Табулює вартість і вартість зі знижкою для переданих меж та кроку.
        static void PrintCostTable(double from, double to, double step)
        {
            const double monthlyRate = 1000;
            Console.WriteLine("{0,10}{1,22}{2,24}", "Місяців", "Без знижки, грн", "Зі знижкою, грн");

            for (double months = from; months <= to + 1e-9; months += step)
            {
                double fullPrice = CalculateCost(months, monthlyRate);
                double discountedPrice = CalculateDiscountedCost(months, monthlyRate);
                Console.WriteLine("{0,10:F1}{1,22:F2}{2,24:F2}", months, fullPrice, discountedPrice);
            }
        }

        // Повертає повну вартість абонемента без виведення на екран.
        static double CalculateCost(double months, double monthlyRate)
        {
            return months * monthlyRate;
        }

        // Повертає вартість зі знижкою 5% для строку від трьох місяців.
        static double CalculateDiscountedCost(double months, double monthlyRate)
        {
            double fullPrice = CalculateCost(months, monthlyRate);
            return months >= 3 ? fullPrice * 0.95 : fullPrice;
        }

        // Будує таблицю вкладеними циклами й рахує підсумки по краях.
        static void ShowPriceTable()
        {
            int rows = ReadInt("Кількість рядків (місяців, 1–20): ", 1, 20);
            int columns = ReadInt("Кількість стовпців (типів, 1–20): ", 1, 20);
            double[] columnTotals = new double[columns];
            double grandTotal = 0;

            Console.WriteLine("Умовний тариф: тип 1 — 500 грн/місяць; наступний тип дорожчий на 250 грн.");
            Console.Write("{0,10}", "Місяць");
            for (int column = 1; column <= columns; column++)
            {
                Console.Write("{0,14}", "Тип " + column);
            }
            Console.WriteLine("{0,16}", "Разом, грн");

            for (int row = 1; row <= rows; row++)
            {
                double rowTotal = 0;
                Console.Write("{0,10}", row);
                for (int column = 1; column <= columns; column++)
                {
                    double monthlyRate = 500 + (column - 1) * 250;
                    double value = row * monthlyRate;
                    rowTotal += value;
                    columnTotals[column - 1] += value;
                    grandTotal += value;
                    Console.Write("{0,14:F2}", value);
                }
                Console.WriteLine("{0,16:F2}", rowTotal);
            }

            Console.Write("{0,10}", "Разом");
            for (int column = 0; column < columns; column++)
            {
                Console.Write("{0,14:F2}", columnTotals[column]);
            }
            Console.WriteLine("{0,16:F2}", grandTotal);
        }

        // Читає число з клавіатури й повторює запит, доки значення не буде в межах.
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                double number;

                if (!double.TryParse(input, out number) || double.IsNaN(number) || double.IsInfinity(number))
                {
                    Console.WriteLine("Помилка: введіть число.");
                    continue;
                }

                if (number < min || number > max)
                {
                    Console.WriteLine("Помилка: значення має бути від " + min + " до " + max + ".");
                    continue;
                }

                return number;
            }
        }

        // Читає ціле число з клавіатури й повторює запит, доки значення не буде в межах.
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                int number;

                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (number < min || number > max)
                {
                    Console.WriteLine("Помилка: значення має бути від " + min + " до " + max + ".");
                    continue;
                }

                return number;
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}



        static void PrintCostRow(double months, double monthlyPrice)
        {
            double fullPrice = monthlyPrice * months;
            double discountedPrice = months >= 3.0 ? fullPrice * 0.95 : fullPrice;
            Console.WriteLine("{0,10:F1}{1,22:F2}{2,24:F2}", months, fullPrice, discountedPrice);
        }

        // Рядки — тривалість у місяцях, стовпці — типи абонементів.
        // Ціни типів умовні для навчальної таблиці: 500 грн і +250 грн за наступний тип.
        static void ShowMonthlyPriceTable()
        {
            Console.Write("Кількість рядків (місяців, 1–20): ");
            int rows;
            if (!TryReadPositiveNumber(out rows))
            {
                Console.WriteLine("Помилка: потрібно ввести додатне ціле число. Повернення до меню.");
                return;
            }

            Console.Write("Кількість стовпців (типів абонемента, 1–20): ");
            int columns;
            if (!TryReadPositiveNumber(out columns))
            {
                Console.WriteLine("Помилка: потрібно ввести додатне ціле число. Повернення до меню.");
                return;
            }

            double[] columnTotals = new double[columns];
            double grandTotal = 0;

            Console.WriteLine();
            Console.WriteLine("Умовна ціна за місяць: тип 1 — 500 грн, кожен наступний тип дорожчий на 250 грн.");
            Console.Write("{0,10}", "Місяць");
            for (int column = 1; column <= columns; column++)
            {
                Console.Write("{0,14}", "Тип " + column);
            }
            Console.WriteLine("{0,16}", "Разом, грн");

            for (int row = 1; row <= rows; row++)
            {
                double rowTotal = 0;
                Console.Write("{0,10}", row);

                for (int column = 1; column <= columns; column++)
                {
                    double monthlyRate = 500 + (column - 1) * 250;
                    double cellPrice = row * monthlyRate;
                    rowTotal += cellPrice;
                    columnTotals[column - 1] += cellPrice;
                    grandTotal += cellPrice;
                    Console.Write("{0,14:F2}", cellPrice);
                }

                Console.WriteLine("{0,16:F2}", rowTotal);
            }

            Console.Write("{0,10}", "Разом");
            for (int column = 0; column < columns; column++)
            {
                Console.Write("{0,14:F2}", columnTotals[column]);
            }
            Console.WriteLine("{0,16:F2}", grandTotal);
        }

        static bool TryReadDouble(out double number)
        {
            string input = Console.ReadLine() ?? "";
            return double.TryParse(input, out number) && !double.IsNaN(number) && !double.IsInfinity(number);
        }

        // Повертає false, якщо ввід порожній, нечисловий, нульовий або від'ємний.
        static bool TryReadPositiveNumber(out int number)
        {
            string input = Console.ReadLine() ?? "";
            return int.TryParse(input, out number) && number > 0 && number <= 20;
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}

