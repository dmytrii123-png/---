using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace FitnessClubApp
{
    internal class Program
    {
        const int CategoryCapacity = 20;
        static int[] categoryIds = new int[CategoryCapacity];
        static string[] categoryNames = new string[CategoryCapacity];
        static bool[] categoryActive = new bool[CategoryCapacity];
        static int categoryCount = 0;
        static int nextCategoryId = 1;
        const int UserCapacity = 50;
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] passwordHashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static bool hasUnsavedChanges = false;
        const string CsvSeparator = ",";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] clientSurnames = new string[Capacity];
            int[] typeIds = new int[Capacity];
            DateTime[] startDates = new DateTime[Capacity];
            int[] durationsMonths = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] isActive = new bool[Capacity];
            int count = 0;
            int nextId = 1;
            bool demoDataAdded = false;

            double[] values = new double[100];
            int valueCount = 0;

            bool running = true;
            int signedInIndex = -1;
            PrintDataPaths();
            LoadAllData(ids, clientSurnames, typeIds, startDates, durationsMonths, prices,
                isActive, Capacity, ref count, ref nextId, ref demoDataAdded, true, ref signedInIndex, "");
            EnsureInitialAdmin();
            while (running)
            {
                if (signedInIndex < 0)
                {
                    Console.WriteLine("=== Вхід до фітнес-клубу ===");
                    Console.WriteLine("1 — увійти");
                    Console.WriteLine("2 — зареєструватися");
                    Console.WriteLine("0 — вихід");
                    Console.Write("Ваш вибір: ");
                    string authChoice = Console.ReadLine() ?? "";
                    if (authChoice == "1") signedInIndex = Login();
                    else if (authChoice == "2") Register();
                    else if (authChoice == "0") running = false;
                    else Console.WriteLine("Немає такого пункту.");
                    continue;
                }

                string currentRole = roles[signedInIndex];
                ShowMenu(currentRole);
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();
                switch (choice)
                {
                    case "1": ShowSubscriptions(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count); Pause(); break;
                    case "2": FindBySurname(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count); Pause(); break;
                    case "3": FindByPriceRange(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count); Pause(); break;
                    case "4": ShowPivotTable(typeIds, startDates, prices, count); Pause(); break;
                    case "5": ShowSummary(ids, startDates, durationsMonths, prices, isActive, count); Pause(); break;
                    case "6": StudyText(); Pause(); break;
                    case "7":
                        if (currentRole == "адміністратор")
                            SaveAllData(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count);
                        else ChangePassword(signedInIndex);
                        Pause();
                        break;
                    case "8":
                        LoadAllData(ids, clientSurnames, typeIds, startDates, durationsMonths, prices,
                            isActive, Capacity, ref count, ref nextId, ref demoDataAdded, false, ref signedInIndex, currentRole);
                        Pause();
                        break;
                    case "9": ExportCsv(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count, currentRole); Pause(); break;
                    case "10": ImportCsv(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                        Capacity, ref count, ref nextId, currentRole); Pause(); break;
                    case "11": ChangePassword(signedInIndex); Pause(); break;
                    case "12": AddSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                        Capacity, ref count, ref nextId, currentRole); Pause(); break;
                    case "13": EditSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count, currentRole); Pause(); break;
                    case "14": DeleteSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, ref count, currentRole); Pause(); break;
                    case "15": ManageCategories(currentRole); Pause(); break;
                    case "16": FillSampleData(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                        Capacity, ref count, ref nextId, ref demoDataAdded, currentRole); Pause(); break;
                    case "17": ShowCostTable(); Pause(); break;
                    case "18": ShowPriceTable(); Pause(); break;
                    case "19": ManageValues(values, ref valueCount, currentRole); break;
                    case "20": ShowAbout(); Pause(); break;
                    case "0": signedInIndex = -1; Console.WriteLine("Вихід із облікового запису."); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
            if (hasUnsavedChanges)
            {
                Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (answer == "так" || answer == "т")
                    SaveAllData(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count);
            }
            Console.WriteLine("До побачення!");
        }

        static void ShowMenu(string role)
        {
            Console.WriteLine("=== Фітнес-клуб ===");
            Console.WriteLine("1 — показати всі абонементи");
            Console.WriteLine("2 — пошук за текстом");
            Console.WriteLine("3 — пошук за діапазоном ціни");
            Console.WriteLine("4 — зведена таблиця за категоріями й місяцями");
            Console.WriteLine("5 — підсумки за абонементами");
            Console.WriteLine("6 — дослід кодів символів і UTF-8");
            if (role == "адміністратор")
            {
                Console.WriteLine("7 — зберегти всі дані у файли");
                Console.WriteLine("8 — завантажити всі дані з файлів");
                Console.WriteLine("9 — експортувати записи у CSV");
                Console.WriteLine("10 — імпортувати записи з CSV");
                Console.WriteLine("11 — змінити пароль");
                Console.WriteLine("12 — додати абонемент");
                Console.WriteLine("13 — змінити абонемент");
                Console.WriteLine("14 — видалити абонемент");
                Console.WriteLine("15 — довідник категорій");
                Console.WriteLine("16 — додати 6 демонстраційних записів");
                Console.WriteLine("17 — таблиця вартості за тривалістю");
                Console.WriteLine("18 — таблиця вартості за місяцями й типами");
                Console.WriteLine("19 — вправа з масивом double");
                Console.WriteLine("20 — довідка про програму");
            }
            else Console.WriteLine("7 — змінити пароль");
            Console.WriteLine("0 — вихід");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PrintDataPaths()
        {
            Console.WriteLine("Файли даних програми:");
            Console.WriteLine("Записи: {0}", PathTo("records.txt"));
            Console.WriteLine("Категорії: {0}", PathTo("categories.txt"));
            Console.WriteLine("Користувачі: {0}", PathTo("users.txt"));
        }

        static void SaveAllData(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count)
        {
            try
            {
                SaveCategories();
                SaveRecords(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive, count);
                SaveUsers();
                hasUnsavedChanges = false;
                Console.WriteLine("Збережено категорій: {0}, абонементів: {1}, користувачів: {2}.",
                    categoryCount, count, userCount);
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося зберегти дані: {0}", error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає дозволу на запис файлів: {0}", error.Message);
            }
        }

        static string EscapeCsv(string value)
        {
            if (value == null) return "";
            bool needsQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (!needsQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int count, string role)
        {
            if (!RequireAdmin(role)) return;
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Код", "Прізвище клієнта", "Код категорії", "Дата початку",
                "Тривалість (міс.)", "Ціна (грн)", "Активний");
            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(clientSurnames[i]),
                    typeIds[i].ToString(CultureInfo.InvariantCulture),
                    startDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    durationsMonths[i].ToString(CultureInfo.InvariantCulture),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    isActive[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine("Експортовано записів: {0}.", count);
                Console.WriteLine("Файл: {0}", path);
            }
            catch (DirectoryNotFoundException error)
            {
                Console.WriteLine("Папку для CSV не знайдено: {0}", error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає прав записати CSV: {0}", error.Message);
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося записати CSV. Перевірте, чи файл не відкритий в Excel: {0}", error.Message);
            }
        }

        static bool TryParseCsvLine(string line, out string[] fields, out string error)
        {
            fields = new string[20];
            error = "";
            int fieldCount = 0;
            bool inQuotes = false;
            bool afterQuote = false;
            StringBuilder field = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char current = line[i];
                if (inQuotes)
                {
                    if (current == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                            afterQuote = true;
                        }
                    }
                    else field.Append(current);
                    continue;
                }

                if (afterQuote)
                {
                    if (current != CsvSeparator[0])
                    {
                        error = "після закривальних лапок очікувався роздільник";
                        return false;
                    }
                    if (fieldCount >= fields.Length)
                    {
                        error = "занадто багато полів";
                        return false;
                    }
                    fields[fieldCount++] = field.ToString();
                    field.Clear();
                    afterQuote = false;
                    continue;
                }

                if (current == CsvSeparator[0])
                {
                    if (fieldCount >= fields.Length)
                    {
                        error = "занадто багато полів";
                        return false;
                    }
                    fields[fieldCount++] = field.ToString();
                    field.Clear();
                }
                else if (current == '"')
                {
                    if (field.Length != 0)
                    {
                        error = "лапки мають стояти на початку поля";
                        return false;
                    }
                    inQuotes = true;
                }
                else field.Append(current);
            }

            if (inQuotes)
            {
                error = "не закрито лапки";
                return false;
            }
            if (fieldCount >= fields.Length)
            {
                error = "занадто багато полів";
                return false;
            }
            fields[fieldCount++] = field.ToString();
            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++) result[i] = fields[i];
            fields = result;
            return true;
        }

        static void ImportCsv(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId, string role)
        {
            if (!RequireAdmin(role)) return;
            Console.WriteLine("1 — додати рядки до наявних записів");
            Console.WriteLine("2 — замінити всі записи даними CSV");
            Console.Write("Оберіть спосіб імпорту: ");
            string choice = (Console.ReadLine() ?? "").Trim();
            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Імпорт скасовано: оберіть 1 або 2.");
                return;
            }

            string path = PathTo("records.csv");
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                int firstDataLine = 0;
                if (lines.Length > 0)
                {
                    string[] first = lines[0].Split(CsvSeparator[0]);
                    int ignoredId;
                    if (!int.TryParse(first[0].Trim('"'), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out ignoredId)) firstDataLine = 1;
                }

                if (choice == "2")
                {
                    count = 0;
                    nextId = 1;
                }

                int accepted = 0;
                int rejected = 0;
                int outsideCapacity = 0;
                int reassignedIds = 0;
                int dataRows = 0;
                string[] errors = new string[lines.Length];

                for (int i = firstDataLine; i < lines.Length; i++)
                {
                    dataRows++;
                    string[] parts;
                    string parseError;
                    if (lines[i].Trim().Length == 0)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": порожній рядок.";
                        continue;
                    }
                    if (!TryParseCsvLine(lines[i], out parts, out parseError))
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": " + parseError + ".";
                        continue;
                    }
                    if (parts.Length != 7)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": полів " + parts.Length + " замість 7.";
                        continue;
                    }

                    int id;
                    int categoryId;
                    int months;
                    DateTime startDate;
                    double price;
                    bool active;
                    if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id) || id <= 0)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": код запису не є додатним цілим числом.";
                        continue;
                    }
                    if (parts[1].Trim().Length == 0)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": не вказано прізвище клієнта.";
                        continue;
                    }
                    if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId)
                        || categoryId <= 0 || CategoryIndex(categoryId) < 0)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": невідомий код категорії.";
                        continue;
                    }
                    if (!DateTime.TryParseExact(parts[3], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out startDate)
                        || startDate > DateTime.MaxValue.AddMonths(-60))
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": дата має формат дд.мм.рррр і повинна існувати.";
                        continue;
                    }
                    if (!int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out months)
                        || months < 1 || months > 60)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": тривалість має бути від 1 до 60 місяців.";
                        continue;
                    }
                    if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out price)
                        || double.IsNaN(price) || double.IsInfinity(price) || price <= 0)
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": ціна має бути додатним числом із крапкою.";
                        continue;
                    }
                    if (!bool.TryParse(parts[6], out active))
                    {
                        errors[rejected++] = "Рядок " + (i + 1) + ": статус має бути True або False.";
                        continue;
                    }

                    if (count >= capacity)
                    {
                        outsideCapacity++;
                        continue;
                    }
                    int storedId = id;
                    if (FindIndexById(ids, count, storedId) >= 0)
                    {
                        while (FindIndexById(ids, count, nextId) >= 0 && nextId < int.MaxValue) nextId++;
                        if (nextId <= 0 || FindIndexById(ids, count, nextId) >= 0)
                        {
                            outsideCapacity++;
                            continue;
                        }
                        storedId = nextId;
                        reassignedIds++;
                    }

                    ids[count] = storedId;
                    clientSurnames[count] = parts[1];
                    typeIds[count] = categoryId;
                    startDates[count] = startDate;
                    durationsMonths[count] = months;
                    prices[count] = price;
                    isActive[count] = active;
                    count++;
                    accepted++;
                    if (storedId < int.MaxValue && nextId <= storedId) nextId = storedId + 1;
                }

                Console.WriteLine("Рядків даних прочитано: {0}.", dataRows);
                Console.WriteLine("Прийнято: {0}.", accepted);
                Console.WriteLine("Відкинуто через помилки: {0}.", rejected);
                Console.WriteLine("Не вмістилися у сховище: {0}.", outsideCapacity);
                if (reassignedIds > 0)
                    Console.WriteLine("Повторні коди замінено новими: {0}.", reassignedIds);
                for (int i = 0; i < rejected; i++) Console.WriteLine(errors[i]);
                if (accepted > 0 || choice == "2") hasUnsavedChanges = true;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("CSV-файл не знайдено: {0}", path);
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку для CSV не знайдено: {0}", path);
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає прав прочитати CSV: {0}", error.Message);
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося прочитати CSV. Можливо, файл відкритий в іншій програмі: {0}", error.Message);
            }
        }

        static void SaveCategories()
        {
            string[] lines = new string[categoryCount];
            for (int i = 0; i < categoryCount; i++)
            {
                lines[i] = categoryIds[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + categoryNames[i] + ";" + categoryActive[i].ToString();
            }
            File.WriteAllLines(PathTo("categories.txt"), lines, Encoding.UTF8);
        }

        static void SaveRecords(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + clientSurnames[i] + ";"
                    + typeIds[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + startDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + durationsMonths[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + prices[i].ToString("R", CultureInfo.InvariantCulture) + ";"
                    + isActive[i].ToString();
            }
            File.WriteAllLines(PathTo("records.txt"), lines, Encoding.UTF8);
        }

        static void SaveUsers()
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + logins[i] + ";"
                    + passwordHashes[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + fullNames[i] + ";"
                    + roles[i] + ";"
                    + userActive[i].ToString();
            }
            File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8);
        }

        static void LoadAllData(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId, ref bool demoDataAdded,
            bool automatic, ref int signedInIndex, string role)
        {
            if (!automatic)
            {
                if (!RequireAdmin(role)) return;
                if (hasUnsavedChanges)
                {
                    Console.Write("Є незбережені зміни. Завантаження замінить дані. Продовжити? (так/ні): ");
                    string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                    if (answer != "так" && answer != "т")
                    {
                        Console.WriteLine("Завантаження скасовано.");
                        return;
                    }
                }
            }

            bool categoriesLoaded = LoadCategories();
            bool usersLoaded = LoadUsers();
            bool recordsLoaded = LoadRecords(ids, clientSurnames, typeIds, startDates,
                durationsMonths, prices, isActive, capacity, ref count, ref nextId);
            if (categoriesLoaded && usersLoaded && recordsLoaded)
            {
                hasUnsavedChanges = false;
                demoDataAdded = count > 0;
                if (!automatic)
                {
                    signedInIndex = -1;
                    EnsureInitialAdmin();
                }
                Console.WriteLine("Завантаження завершено: категорії, користувачі, абонементи.");
            }
        }

        static bool LoadCategories()
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                categoryCount = 0;
                nextCategoryId = 1;
                Console.WriteLine("Файл категорій поки відсутній.");
                return true;
            }
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                categoryCount = 0;
                nextCategoryId = 1;
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (categoryCount == CategoryCapacity) break;
                    string[] parts = lines[i].Split(';');
                    int id;
                    bool active;
                    if (parts.Length != 3
                        || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id)
                        || !bool.TryParse(parts[2], out active)
                        || id <= 0 || parts[1].Length == 0) continue;
                    categoryIds[categoryCount] = id;
                    categoryNames[categoryCount] = parts[1];
                    categoryActive[categoryCount] = active;
                    categoryCount++;
                    if (id < int.MaxValue && nextCategoryId <= id) nextCategoryId = id + 1;
                }
                Console.WriteLine("Завантажено категорій: {0}.", categoryCount);
                return true;
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося прочитати категорії: {0}", error.Message);
                return false;
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає дозволу прочитати категорії: {0}", error.Message);
                return false;
            }
        }

        static bool LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                userCount = 0;
                nextUserId = 1;
                Console.WriteLine("Файл користувачів поки відсутній.");
                return true;
            }
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                userCount = 0;
                nextUserId = 1;
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (userCount == UserCapacity) break;
                    string[] parts = lines[i].Split(';');
                    int id;
                    int hash;
                    bool active;
                    if (parts.Length != 6
                        || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id)
                        || !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out hash)
                        || !bool.TryParse(parts[5], out active)
                        || id <= 0 || parts[1].Length == 0 || parts[3].Length == 0
                        || (parts[4] != "користувач" && parts[4] != "адміністратор")) continue;
                    userIds[userCount] = id;
                    logins[userCount] = parts[1];
                    passwordHashes[userCount] = hash;
                    fullNames[userCount] = parts[3];
                    roles[userCount] = parts[4];
                    userActive[userCount] = active;
                    userCount++;
                    if (id < int.MaxValue && nextUserId <= id) nextUserId = id + 1;
                }
                Console.WriteLine("Завантажено користувачів: {0}.", userCount);
                return true;
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося прочитати користувачів: {0}", error.Message);
                return false;
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає дозволу прочитати користувачів: {0}", error.Message);
                return false;
            }
        }

        static bool LoadRecords(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                count = 0;
                nextId = 1;
                Console.WriteLine("Файл абонементів поки відсутній.");
                return true;
            }
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                count = 0;
                nextId = 1;
                int invalidRows = 0;
                int overflowRows = 0;
                string[] rowErrors = new string[lines.Length];
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 7)
                    {
                        rowErrors[invalidRows++] = "Рядок " + (i + 1) + ": очікується 7 полів.";
                        continue;
                    }
                    int id;
                    int categoryId;
                    int months;
                    DateTime startDate;
                    double price;
                    bool active;
                    if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id)
                        || !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out categoryId)
                        || !DateTime.TryParseExact(parts[3], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate)
                        || startDate > DateTime.MaxValue.AddMonths(-60)
                        || !int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out months)
                        || !double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out price)
                        || !bool.TryParse(parts[6], out active)
                        || id <= 0 || parts[1].Length == 0 || months < 1 || months > 60
                        || double.IsNaN(price) || double.IsInfinity(price) || price <= 0)
                    {
                        rowErrors[invalidRows++] = "Рядок " + (i + 1) + ": неправильний код, дата або значення поля.";
                        continue;
                    }
                    if (FindIndexById(ids, count, id) >= 0)
                    {
                        rowErrors[invalidRows++] = "Рядок " + (i + 1) + ": код запису повторюється.";
                        continue;
                    }
                    if (count >= capacity)
                    {
                        overflowRows++;
                        continue;
                    }
                    ids[count] = id;
                    clientSurnames[count] = parts[1];
                    typeIds[count] = categoryId;
                    startDates[count] = startDate;
                    durationsMonths[count] = months;
                    prices[count] = price;
                    isActive[count] = active;
                    count++;
                    if (id < int.MaxValue && nextId <= id) nextId = id + 1;
                }
                Console.WriteLine("Завантажено абонементів: {0}.", count);
                Console.WriteLine("Пропущено некоректних рядків: {0}.", invalidRows);
                Console.WriteLine("Не вмістилися у сховище: {0}.", overflowRows);
                for (int i = 0; i < invalidRows; i++) Console.WriteLine(rowErrors[i]);
                return true;
            }
            catch (IOException error)
            {
                Console.WriteLine("Не вдалося прочитати абонементи: {0}", error.Message);
                return false;
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Немає дозволу прочитати абонементи: {0}", error.Message);
                return false;
            }
        }

        static void EnsureInitialAdmin()
        {
            if (userCount != 0) return;
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            passwordHashes[0] = PasswordHash("admin123");
            fullNames[0] = "Адміністратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount++;
            hasUnsavedChanges = true;
            Console.WriteLine("Створено початковий обліковий запис адміністратора.");
            Console.WriteLine("Для першого входу: логін admin, пароль admin123.");
        }

        static int PasswordHash(string password)
        {
            unchecked
            {
                int hash = 7;
                for (int i = 0; i < password.Length; i++)
                {
                    hash = hash * 31 + (int)password[i];
                }
                return hash;
            }
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static string ReadLogin(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                bool validCharacters = true;
                for (int i = 0; i < value.Length; i++)
                {
                    char ch = value[i];
                    if (!char.IsLetterOrDigit(ch) && ch != '.' && ch != '_' && ch != '-')
                    {
                        validCharacters = false;
                        break;
                    }
                }
                if (value.Length >= 3 && value.Length <= 20 && validCharacters) return value;
                Console.WriteLine("Логін має містити 3–20 літер, цифр або символів . _ -.");
            }
        }

        static void Register()
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Сховище користувачів заповнене.");
                return;
            }
            string login = ReadLogin("Новий логін: ");
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLowerInvariant() == login.ToLowerInvariant())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return;
                }
            }
            string password = ReadPassword("Пароль (не менше 4 символів): ");
            if (password.Length < 4 || password.Length > 64)
            {
                Console.WriteLine("Пароль має містити від 4 до 64 символів.");
                return;
            }
            string fullName = ReadText("Прізвище та ім'я: ");
            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;
            Console.WriteLine("Обліковий запис створено. Увійдіть, використовуючи новий логін.");
        }

        static int Login()
        {
            string login = ReadLogin("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);
            for (int i = 0; i < userCount; i++)
            {
                if (userActive[i] && logins[i].ToLowerInvariant() == login.ToLowerInvariant()
                    && passwordHashes[i] == hash)
                {
                    Console.WriteLine("Вітаємо, {0} ({1}).", fullNames[i], roles[i]);
                    return i;
                }
            }
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int userIndex)
        {
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != passwordHashes[userIndex])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }
            string first = ReadPassword("Новий пароль (не менше 4 символів): ");
            string second = ReadPassword("Повторіть новий пароль: ");
            if (first.Length < 4 || first.Length > 64)
            {
                Console.WriteLine("Пароль має містити від 4 до 64 символів.");
                return;
            }
            if (first != second)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }
            passwordHashes[userIndex] = PasswordHash(first);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль змінено.");
        }

        static bool RequireAdmin(string role)
        {
            if (role == "адміністратор") return true;
            Console.WriteLine("Дію дозволено лише адміністратору.");
            return false;
        }

        static void StudyText()
        {
            Console.Write("Введіть текст для досліду (можна додати емодзі): ");
            string text = Console.ReadLine() ?? "";
            PrintCodeTable(text);
            Console.WriteLine("Unicode-символів: {0}; одиниць UTF-16 у String.Length: {1}; байтів UTF-8: {2}.",
                CountUnicodeSymbols(text), text.Length, Encoding.UTF8.GetByteCount(text));
            Console.WriteLine("Приклад однакової кількості символів із різним обсягом UTF-8:");
            string[] examples = { "ABCD", "АБВГ", "😀😃😄😁" };
            for (int i = 0; i < examples.Length; i++)
            {
                Console.WriteLine("{0} — {1} символи, {2} байтів.", examples[i],
                    CountUnicodeSymbols(examples[i]), Encoding.UTF8.GetByteCount(examples[i]));
            }
            Console.WriteLine("Length рахує кодові одиниці UTF-16; пара сурогатів для емодзі — це один символ Unicode.");
        }

        static void PrintCodeTable(string text)
        {
            Console.WriteLine("{0,-10} {1,-12} {2,12} {3,10}", "Символ", "Код Unicode", "ASCII", "UTF-8 байт");
            for (int i = 0; i < text.Length; i++)
            {
                string symbol = text.Substring(i, 1);
                int code = text[i];
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text, i);
                    i++;
                }
                string asciiCode = code <= 127 ? code.ToString() : "не ASCII";
                Console.WriteLine("{0,-10} U+{1:X4} {2,12} {3,10}", symbol, code, asciiCode,
                    Encoding.UTF8.GetByteCount(symbol));
            }
        }

        static int CountUnicodeSymbols(string text)
        {
            int count = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) i++;
                count++;
            }
            return count;
        }

        static void ShowAbout()
        {
            Console.WriteLine("Наскрізний проєкт №3: Фітнес-клуб.");
            Console.WriteLine("Головна сутність: абонемент.");
            Console.WriteLine("Поля: номер; прізвище клієнта; код типу абонемента; дата початку;");
            Console.WriteLine("кількість місяців; ціна; ознака активності.");
            Console.WriteLine("Тип абонемента вибирається з довідника категорій.");
            Console.WriteLine("Зведена таблиця показує категорії за місяцями та підсумки по краях.");
            Console.WriteLine("Підсумок: кількість активних абонементів, строк яких завершується за 7 днів.");
            Console.WriteLine("Також можна знайти, змінити та видалити записи за їхнім номером.");
        }

        static void ShowSubscriptions(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Абонементів поки немає.");
                return;
            }

            Console.WriteLine("{0,4}{1,-24}{2,-22}{3,12}{4,9}{5,14}{6,11}",
                "No", "Прізвище", "Категорія", "Початок", "Міс.", "Ціна, грн", "Активний");

            for (int i = 0; i < count; i++)
            {
                string activeText = isActive[i] ? "так" : "ні";
                Console.WriteLine("{0,4}{1}{2}{3,12}{4,9}{5,14:F2}{6,11}",
                    ids[i], Fit(clientSurnames[i], 24), Fit(CategoryName(typeIds[i]), 22), startDates[i].ToString("dd.MM.yyyy"),
                    durationsMonths[i], prices[i], activeText);
            }

            Console.WriteLine("Записів: {0}.", count);
        }

        static void PrintSubscriptionHeader()
        {
            Console.WriteLine("{0,4}{1,-24}{2,-22}{3,12}{4,9}{5,14}{6,11}",
                "No", "Прізвище", "Категорія", "Початок", "Міс.", "Ціна, грн", "Активний");
        }

        static void PrintSubscriptionRow(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int index)
        {
            string activeText = isActive[index] ? "так" : "ні";
            Console.WriteLine("{0,4}{1}{2}{3,12}{4,9}{5,14:F2}{6,11}",
                ids[index], Fit(clientSurnames[index], 24), Fit(CategoryName(typeIds[index]), 22), startDates[index].ToString("dd.MM.yyyy"),
                durationsMonths[index], prices[index], activeText);
        }

        static void FindBySurname(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            string query = ReadSearchQuery("Пошуковий текст: ");
            int mode = ReadInt("1 — містить текст; 2 — починається з тексту: ", 1, 2);
            bool startsWith = mode == 2;
            int foundCount = 0;
            for (int i = 0; i < count; i++)
            {
                bool surnameMatch = TextMatches(clientSurnames[i], query, startsWith);
                bool categoryMatch = TextMatches(CategoryName(typeIds[i]), query, startsWith);
                if (surnameMatch || categoryMatch)
                {
                    if (foundCount == 0)
                    {
                        PrintSubscriptionHeader();
                    }
                    PrintSubscriptionRow(ids, clientSurnames, typeIds, startDates,
                        durationsMonths, prices, isActive, i);
                    Console.Write("Збіг у полі: ");
                    if (surnameMatch) Console.Write("прізвище");
                    if (surnameMatch && categoryMatch) Console.Write("; ");
                    if (categoryMatch) Console.Write("категорія");
                    Console.WriteLine();
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine("Збігів за фрагментом «{0}» не знайдено.", query);
            }
            else
            {
                Console.WriteLine("Знайдено записів: {0}.", foundCount);
            }
        }

        static void FindByPriceRange(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            double from = ReadDouble("Нижня межа ціни: ", 0.01, 1000000);
            double to = ReadDouble("Верхня межа ціни: ", 0.01, 1000000);
            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (foundCount == 0)
                    {
                        PrintSubscriptionHeader();
                    }
                    PrintSubscriptionRow(ids, clientSurnames, typeIds, startDates,
                        durationsMonths, prices, isActive, i);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine("Абонементів із ціною від {0:F2} до {1:F2} грн не знайдено.", from, to);
            }
            else
            {
                Console.WriteLine("Знайдено записів: {0}.", foundCount);
            }
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void EditSubscription(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, int count, string role)
        {
            if (!RequireAdmin(role)) return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер абонемента для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine("Абонемента №{0} немає.", id);
                return;
            }

            Console.WriteLine("Поточний запис:");
            PrintSubscriptionHeader();
            PrintSubscriptionRow(ids, clientSurnames, typeIds, startDates,
                durationsMonths, prices, isActive, index);
            Console.WriteLine("Номер не змінюється. Enter у полі залишає його без змін.");

            clientSurnames[index] = ReadOptionalText("Прізвище клієнта", clientSurnames[index]);
            int newCategoryId = ReadOptionalCategoryId(typeIds[index]);
            if (newCategoryId != 0)
            {
                typeIds[index] = newCategoryId;
            }
            startDates[index] = ReadOptionalDate("Дата початку", startDates[index]);
            durationsMonths[index] = ReadOptionalInt("Тривалість у місяцях", durationsMonths[index], 1, 60);
            prices[index] = ReadOptionalDouble("Ціна у гривнях", prices[index], 0.01, 1000000);
            isActive[index] = ReadOptionalBool("Абонемент активний (так/ні)", isActive[index]);

            hasUnsavedChanges = true;
            Console.WriteLine("Абонемент №{0} оновлено.", ids[index]);
            PrintSubscriptionRow(ids, clientSurnames, typeIds, startDates,
                durationsMonths, prices, isActive, index);
        }

        static void DeleteSubscription(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive, ref int count, string role)
        {
            if (!RequireAdmin(role)) return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер абонемента для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine("Абонемента №{0} немає.", id);
                return;
            }

            Console.Write("Видалити абонемент №{0} ({1})? (так/ні): ", id, clientSurnames[index]);
            string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (answer != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clientSurnames[i] = clientSurnames[i + 1];
                typeIds[i] = typeIds[i + 1];
                startDates[i] = startDates[i + 1];
                durationsMonths[i] = durationsMonths[i + 1];
                prices[i] = prices[i + 1];
                isActive[i] = isActive[i + 1];
            }

            count--;
            hasUnsavedChanges = true;
            Console.WriteLine("Абонемент №{0} видалено. Лишилося записів: {1}.", id, count);
        }

        static void CalculateSummary(int[] ids, double[] prices, DateTime[] startDates,
            int[] durationsMonths, bool[] isActive, int count, out int recordCount,
            out int expiringCount, out double maximumPrice, out int maximumId,
            out double minimumPrice, out int minimumId, out double averagePrice)
        {
            recordCount = count;
            expiringCount = 0;
            maximumPrice = 0;
            maximumId = 0;
            minimumPrice = 0;
            minimumId = 0;
            averagePrice = 0;

            if (count == 0)
            {
                return;
            }

            maximumPrice = prices[0];
            maximumId = ids[0];
            minimumPrice = prices[0];
            minimumId = ids[0];
            double sum = 0;
            DateTime today = DateTime.Today;
            DateTime lastDay = today.AddDays(7);

            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
                if (prices[i] > maximumPrice)
                {
                    maximumPrice = prices[i];
                    maximumId = ids[i];
                }
                if (prices[i] < minimumPrice)
                {
                    minimumPrice = prices[i];
                    minimumId = ids[i];
                }

                DateTime endDate = startDates[i].AddMonths(durationsMonths[i]).Date;
                if (isActive[i] && endDate >= today && endDate <= lastDay)
                {
                    expiringCount++;
                }
            }

            averagePrice = sum / count;
        }

        static void ShowSummary(int[] ids, DateTime[] startDates, int[] durationsMonths,
            double[] prices, bool[] isActive, int count)
        {
            CalculateSummary(ids, prices, startDates, durationsMonths, isActive, count,
                out int recordCount, out int expiringCount, out double maximumPrice, out int maximumId,
                out double minimumPrice, out int minimumId, out double averagePrice);

            Console.WriteLine("Кількість записів: {0}.", recordCount);
            Console.WriteLine("Активних абонементів, що завершуються за 7 днів: {0}.", expiringCount);
            if (recordCount == 0)
            {
                Console.WriteLine("Сховище порожнє: min, max і середню ціну обчислити неможливо.");
                return;
            }

            Console.WriteLine("Найбільша ціна: {0:F2} грн, абонемент №{1}.", maximumPrice, maximumId);
            Console.WriteLine("Найменша ціна: {0:F2} грн, абонемент №{1}.", minimumPrice, minimumId);
            Console.WriteLine("Середня ціна: {0:F2} грн.", averagePrice);
        }

        static string ReadOptionalText(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write("{0} [{1}]: ", prompt, currentValue);
                string input = Normalize(Console.ReadLine() ?? "");
                if (input.Length == 0) return currentValue;
                if (input.Length <= 40 && LooksLikeName(input)) return input;
                Console.WriteLine("Введіть щонайменше дві літери; дозволені пробіли, дефіс і апостроф.");
            }
        }

        static int ReadOptionalInt(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                Console.Write("{0} [{1}]: ", prompt, currentValue);
                string input = Console.ReadLine() ?? "";
                if (input.Trim().Length == 0)
                {
                    return currentValue;
                }

                int value;
                if (int.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Помилка: введіть ціле число від {0} до {1} або натисніть Enter.", min, max);
            }
        }

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write("{0} [{1:F2}]: ", prompt, currentValue);
                string input = Console.ReadLine() ?? "";
                if (input.Trim().Length == 0)
                {
                    return currentValue;
                }

                double value;
                if (double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                    && !double.IsNaN(value) && !double.IsInfinity(value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Помилка: введіть число від {0} до {1} або натисніть Enter.", min, max);
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write("{0} [{1:dd.MM.yyyy}]: ", prompt, currentValue);
                string input = Console.ReadLine() ?? "";
                if (input.Trim().Length == 0)
                {
                    return currentValue;
                }

                DateTime value;
                if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out value) && value <= DateTime.MaxValue.AddMonths(-60))
                {
                    return value;
                }
                Console.WriteLine("Помилка: введіть коректну дату дд.мм.рррр або натисніть Enter.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue)
        {
            while (true)
            {
                string currentText = currentValue ? "так" : "ні";
                Console.Write("{0} [{1}]: ", prompt, currentText);
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (input == "так" || input == "т")
                {
                    return true;
                }
                if (input == "ні" || input == "н")
                {
                    return false;
                }
                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }
        }

        static void AddSubscription(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId, string role)
        {
            if (!RequireAdmin(role)) return;
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене. Новий абонемент додати не можна.");
                return;
            }

            string surname = ReadText("Прізвище клієнта: ");
            int typeId = SelectActiveCategoryId();
            if (typeId == 0)
            {
                Console.WriteLine("Спочатку додайте активну категорію в довідник.");
                return;
            }
            DateTime startDate = ReadDate("Дата початку (дд.мм.рррр): ");
            int months = ReadInt("Тривалість у місяцях (1–60): ", 1, 60);
            double price = ReadDouble("Ціна абонемента у гривнях (0,01–1000000): ", 0.01, 1000000);
            bool active = ReadBool("Абонемент активний? (так/ні): ");

            int newId;
            bool stored = StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths,
                prices, isActive, capacity, ref count, ref nextId, surname, typeId, startDate,
                months, price, active, out newId);

            if (stored)
            {
                hasUnsavedChanges = true;
                Console.WriteLine("Додано абонемент №{0}.", newId);
            }
            else
            {
                Console.WriteLine("Сховище заповнене. Абонемент не додано.");
            }
        }

        static bool StoreSubscription(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId, string surname, int typeId,
            DateTime startDate, int months, double price, bool active, out int assignedId)
        {
            if (count >= capacity)
            {
                assignedId = 0;
                return false;
            }

            assignedId = nextId;
            ids[count] = assignedId;
            clientSurnames[count] = surname;
            typeIds[count] = typeId;
            startDates[count] = startDate;
            durationsMonths[count] = months;
            prices[count] = price;
            isActive[count] = active;
            count++;
            nextId++;
            return true;
        }

        // Додає шість прикладів без введення з клавіатури; дати рахуються від сьогодні.
        static void FillSampleData(int[] ids, string[] clientSurnames, int[] typeIds,
            DateTime[] startDates, int[] durationsMonths, double[] prices, bool[] isActive,
            int capacity, ref int count, ref int nextId, ref bool demoDataAdded, string role)
        {
            if (!RequireAdmin(role)) return;
            if (demoDataAdded)
            {
                Console.WriteLine("Демонстраційні записи вже додані.");
                return;
            }

            const int sampleCount = 6;
            if (capacity - count < sampleCount)
            {
                Console.WriteLine("Для шести демонстраційних записів бракує місця.");
                return;
            }

            DateTime today = DateTime.Today;
            if (categoryCount == 0)
            {
                AddDefaultCategories();
            }
            int sampleType1 = FirstActiveCategoryId();
            int sampleType2 = ActiveCategoryIdAt(1, sampleType1);
            int sampleType3 = ActiveCategoryIdAt(2, sampleType2);
            if (sampleType1 == 0)
            {
                Console.WriteLine("Додайте принаймні одну активну категорію.");
                return;
            }
            int assignedId;
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Бондаренко", sampleType1, today.AddDays(-29), 1, 1200, true, out assignedId);
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Коваленко", sampleType2, today.AddDays(-27), 1, 1800, true, out assignedId);
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Мельник", sampleType1, today.AddMonths(-3).AddDays(2), 3, 3200, true, out assignedId);
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Шевченко", sampleType3, today.AddMonths(-6), 12, 6700, true, out assignedId);
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Петренко", sampleType2, today.AddMonths(-1), 6, 4100, true, out assignedId);
            StoreSubscription(ids, clientSurnames, typeIds, startDates, durationsMonths, prices, isActive,
                capacity, ref count, ref nextId, "Ткаченко", sampleType3, today.AddDays(-29), 1, 900, false, out assignedId);

            demoDataAdded = true;
            hasUnsavedChanges = true;
            Console.WriteLine("Додано 6 демонстраційних абонементів.");
        }

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Replace('\t', ' ').Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static bool LooksLikeName(string value)
        {
            if (value == null || value.Length < 2) return false;
            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letterCount++;
                else if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
            }
            return letterCount >= 2;
        }

        static string Fit(string value, int width)
        {
            value = value ?? "";
            if (width <= 0) return "";
            if (value.Length <= width) return value.PadRight(width);
            if (width <= 3) return value.Substring(0, width);
            return value.Substring(0, width - 3) + "...";
        }

        static bool TextMatches(string value, string query, bool startsWith)
        {
            string normalizedValue = Normalize(value);
            string normalizedQuery = Normalize(query);
            if (startsWith)
                return normalizedValue.StartsWith(normalizedQuery, StringComparison.OrdinalIgnoreCase);
            return normalizedValue.IndexOf(normalizedQuery, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string ReadSearchQuery(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                if (value.Length > 0 && value.Length <= 60) return value;
                Console.WriteLine("Запит має містити від 1 до 60 символів.");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine() ?? "");
                if (value.Length >= 2 && value.Length <= 40 && LooksLikeName(value)) return value;
                Console.WriteLine("Введіть щонайменше дві літери; дозволені пробіли, дефіс і апостроф.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                int value;
                if (int.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine("Помилка: введіть ціле число від {0} до {1}.", min, max);
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                double value;
                if (double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                    && !double.IsNaN(value) && !double.IsInfinity(value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine("Помилка: введіть число від {0} до {1}.", min, max);
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                DateTime value;
                if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out value) && value <= DateTime.MaxValue.AddMonths(-60))
                {
                    return value;
                }

                Console.WriteLine("Помилка: введіть дату дд.мм.рррр, для якої можна обчислити завершення абонемента.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (input == "так" || input == "т")
                {
                    return true;
                }
                if (input == "ні" || input == "н")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static string CategoryName(int id)
        {
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryIds[i] == id)
                {
                    return categoryNames[i];
                }
            }
            return "(невідома)";
        }

        static int CategoryIndex(int id)
        {
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void AddDefaultCategories()
        {
            AddCategoryValue("Звичайний");
            AddCategoryValue("Преміум");
            AddCategoryValue("Сімейний");
        }

        static bool AddCategoryValue(string name)
        {
            if (categoryCount >= CategoryCapacity)
            {
                return false;
            }
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryNames[i].ToLowerInvariant() == name.ToLowerInvariant())
                {
                    return false;
                }
            }
            categoryIds[categoryCount] = nextCategoryId;
            categoryNames[categoryCount] = name;
            categoryActive[categoryCount] = true;
            categoryCount++;
            nextCategoryId++;
            hasUnsavedChanges = true;
            return true;
        }

        static void ManageCategories(string role)
        {
            if (!RequireAdmin(role)) return;
            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Довідник категорій ===");
                Console.WriteLine("1 — переглянути всі позиції");
                Console.WriteLine("2 — додати категорію");
                Console.WriteLine("3 — вимкнути категорію");
                Console.WriteLine("0 — повернутися");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                if (choice == "1") ListCategories();
                else if (choice == "2") AddCategory(role);
                else if (choice == "3") DisableCategory(role);
                else if (choice == "0") running = false;
                else Console.WriteLine("Немає такого пункту.");
            }
        }

        static void ListCategories()
        {
            if (categoryCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            Console.WriteLine("{0,5} {1,-28} {2}", "Код", "Назва", "Стан");
            for (int i = 0; i < categoryCount; i++)
            {
            Console.WriteLine("{0,5} {1} {2}", categoryIds[i], Fit(categoryNames[i], 28),
                    categoryActive[i] ? "активна" : "вимкнена");
            }
        }

        static void AddCategory(string role)
        {
            if (!RequireAdmin(role)) return;
            if (categoryCount >= CategoryCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }
            string name = ReadText("Назва категорії: ");
            if (AddCategoryValue(name))
            {
                Console.WriteLine("Категорію додано.");
            }
            else
            {
                Console.WriteLine("Така назва вже є або довідник заповнений.");
            }
        }

        static void DisableCategory(string role)
        {
            if (!RequireAdmin(role)) return;
            if (categoryCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            ListCategories();
            int id = ReadInt("Код категорії для вимкнення: ", 1, int.MaxValue);
            int index = CategoryIndex(id);
            if (index < 0)
            {
                Console.WriteLine("Такої категорії немає.");
                return;
            }
            if (!categoryActive[index])
            {
                Console.WriteLine("Категорію вже вимкнено.");
                return;
            }
            categoryActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine("Категорію вимкнено. Старі записи й далі показують її назву.");
        }

        static int SelectActiveCategoryId()
        {
            bool anyActive = false;
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryActive[i]) anyActive = true;
            }
            if (!anyActive)
            {
                Console.WriteLine("Немає активних категорій. Додайте категорію в довіднику.");
                return 0;
            }
            Console.WriteLine("Активні категорії:");
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryActive[i])
                    Console.WriteLine("{0,5} {1}", categoryIds[i], categoryNames[i]);
            }
            while (true)
            {
                int id = ReadInt("Введіть код категорії: ", 1, int.MaxValue);
                int index = CategoryIndex(id);
                if (index >= 0 && categoryActive[index]) return id;
                Console.WriteLine("Оберіть код наявної активної категорії.");
            }
        }

        static int ReadOptionalCategoryId(int currentId)
        {
            Console.WriteLine("Enter залишає поточну категорію ({0}).", CategoryName(currentId));
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryActive[i])
                    Console.WriteLine("{0,5} {1}", categoryIds[i], categoryNames[i]);
            }
            while (true)
            {
                Console.Write("Новий код категорії [Enter — без змін]: ");
                string input = Console.ReadLine() ?? "";
                if (input.Trim().Length == 0) return 0;
                int id;
                if (int.TryParse(input, out id))
                {
                    int index = CategoryIndex(id);
                    if (index >= 0 && categoryActive[index]) return id;
                }
                Console.WriteLine("Введіть код активної категорії або натисніть Enter.");
            }
        }

        static int FirstActiveCategoryId()
        {
            for (int i = 0; i < categoryCount; i++)
                if (categoryActive[i]) return categoryIds[i];
            return 0;
        }

        static int ActiveCategoryIdAt(int activeNumber, int fallback)
        {
            int seen = 0;
            for (int i = 0; i < categoryCount; i++)
            {
                if (categoryActive[i])
                {
                    if (seen == activeNumber) return categoryIds[i];
                    seen++;
                }
            }
            return fallback;
        }

        static double[,] BuildGrid(int[] typeIds, DateTime[] startDates, double[] prices,
            int count, bool sumPrices)
        {
            const int monthCount = 12;
            double[,] grid = new double[categoryCount, monthCount];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(typeIds[k]);
                int col = startDates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < monthCount)
                {
                    grid[row, col] += sumPrices ? prices[k] : 1;
                }
            }
            return grid;
        }

        static void ShowPivotTable(int[] typeIds, DateTime[] startDates,
            double[] prices, int count)
        {
            Console.WriteLine("1 — кількість абонементів; 2 — сума цін.");
            int mode = ReadInt("Режим: ", 1, 2);
            bool sumPrices = mode == 2;
            double[,] grid = BuildGrid(typeIds, startDates, prices, count, sumPrices);
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            double[] colTotals = new double[cols];
            double grandTotal = 0;

            Console.Write("{0,-22}", "Категорія");
            for (int j = 0; j < cols; j++) Console.Write("{0,8}", months[j]);
            Console.WriteLine("{0,10}", "Разом");
            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
            Console.Write("{0}", Fit(categoryNames[i] + (categoryActive[i] ? "" : " (вимк.)"), 22));
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write("{0,8:0.##}", grid[i, j]);
                }
                Console.WriteLine("{0,10:0.##}", rowTotal);
                grandTotal += rowTotal;
            }
            Console.Write("{0,-22}", "Разом");
            double columnSum = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write("{0,8:0.##}", colTotals[j]);
                columnSum += colTotals[j];
            }
            Console.WriteLine("{0,10:0.##}", grandTotal);
            Console.WriteLine("Сума підсумків рядків: {0:0.##}", grandTotal);
            Console.WriteLine("Сума підсумків стовпців: {0:0.##}", columnSum);
            Console.WriteLine("Перевірка: {0}.", Math.Abs(grandTotal - columnSum) < 0.005 ? "збігаються" : "є розбіжність");
            if (count == 0) Console.WriteLine("Сховище записів порожнє; комірки дорівнюють нулю.");
            Console.WriteLine("Режим: {0}.", sumPrices ? "сума цін" : "кількість записів");
        }

        static void ShowCostTable()
        {
            double from = ReadDouble("Початок проміжку в місяцях: ", 0.1, 120);
            double to = ReadDouble("Кінець проміжку в місяцях: ", from, 120);
            double step = ReadDouble("Додатний крок: ", 0.1, 120);
            double intervals = (to - from) / step;

            if (intervals < 7 - 1e-9 || intervals > 999)
            {
                Console.WriteLine("Задайте проміжок щонайменше на 8 рядків і не більше ніж на 1000.");
                return;
            }

            double monthlyPrice = ReadDouble("Ціна за місяць у гривнях: ", 0.01, 1000000);
            PrintCostTable(from, to, step, monthlyPrice);
        }

        static void PrintCostTable(double from, double to, double step, double monthlyPrice)
        {
            Console.WriteLine("Знижка 5% діє для абонементів від 3 місяців.");
            Console.WriteLine("{0,10}{1,22}{2,24}", "Місяців", "Без знижки, грн", "Зі знижкою, грн");

            for (double months = from; months <= to + 1e-9; months += step)
            {
                double fullPrice = CalculateCost(months, monthlyPrice);
                double discountedPrice = CalculateDiscountedCost(months, monthlyPrice);
                Console.WriteLine("{0,10:F1}{1,22:F2}{2,24:F2}", months, fullPrice, discountedPrice);
            }
        }

        static double CalculateCost(double months, double monthlyPrice)
        {
            return months * monthlyPrice;
        }

        static double CalculateDiscountedCost(double months, double monthlyPrice)
        {
            double fullPrice = CalculateCost(months, monthlyPrice);
            return months >= 3 ? fullPrice * 0.95 : fullPrice;
        }

        static void ShowPriceTable()
        {
            int rows = ReadInt("Кількість рядків (місяців, 1–20): ", 1, 20);
            int columns = ReadInt("Кількість стовпців (типів, 1–20): ", 1, 20);
            double[] columnTotals = new double[columns];
            double grandTotal = 0;

            Console.WriteLine("Умовний тариф: тип 1 — 500 грн/місяць; кожен наступний тип дорожчий на 250 грн.");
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

        static void ManageValues(double[] values, ref int count, string role)
        {
            if (!RequireAdmin(role)) return;
            bool managing = true;
            while (managing)
            {
                Console.WriteLine("=== Масив double (лабораторна 9) ===");
                Console.WriteLine("1 — додати значення");
                Console.WriteLine("2 — видалити значення за номером");
                Console.WriteLine("3 — показати значення");
                Console.WriteLine("4 — сума, середнє та максимум");
                Console.WriteLine("5 — дослід передавання за значенням і масиву");
                Console.WriteLine("0 — повернутися до головного меню");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        double newValue = ReadDouble("Числове значення: ", -1000000000, 1000000000);
                        AddValue(values, ref count, newValue, values.Length);
                        Pause();
                        break;
                    case "2":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній.");
                        }
                        else
                        {
                            int number = ReadInt("Номер значення для видалення: ", 1, count);
                            RemoveAt(values, ref count, number - 1);
                        }
                        Pause();
                        break;
                    case "3":
                        PrintValues(values, count);
                        Pause();
                        break;
                    case "4":
                        Statistics(values, count, out double sum, out double average);
                        FindMaximum(values, count, out double maximum, out int maximumIndex);
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній. Сума й середнє дорівнюють нулю.");
                        }
                        else
                        {
                            Console.WriteLine("Сума: {0:F2}; середнє: {1:F2}.", sum, average);
                            Console.WriteLine("Максимум: {0:F2}, номер: {1}.", maximum, maximumIndex + 1);
                        }
                        Pause();
                        break;
                    case "5":
                        ShowPassByValueDemo();
                        Pause();
                        break;
                    case "0":
                        managing = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine("Значення додано.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер. Масив не змінено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0;
            Console.WriteLine("Значення видалено.");
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine("{0,6}{1,16}", "Номер", "Значення");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("{0,6}{1,16:F2}", i + 1, values[i]);
            }
        }

        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static void FindMaximum(double[] values, int count, out double maximum, out int index)
        {
            if (count <= 0)
            {
                maximum = 0;
                index = -1;
                return;
            }

            maximum = values[0];
            index = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maximum)
                {
                    maximum = values[i];
                    index = i;
                }
            }
        }

        static void ShowPassByValueDemo()
        {
            int number = 5;
            double[] sample = { 50, 70, 90 };
            Console.WriteLine("До: число = {0}; перший елемент = {1:F2}.", number, sample[0]);
            ChangeNumberWithoutRef(number);
            ChangeFirstArrayValue(sample);
            Console.WriteLine("Після: число = {0}; перший елемент = {1:F2}.", number, sample[0]);
        }

        static void ChangeNumberWithoutRef(int number)
        {
            number = 999;
        }

        static void ChangeFirstArrayValue(double[] values)
        {
            if (values.Length > 0)
            {
                values[0] += 100;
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
