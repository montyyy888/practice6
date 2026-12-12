using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Practice12
{
    internal class Program
    {
        // Шлях будуємо від папки програми, а не від робочої папки процесу
        static string Dir = AppContext.BaseDirectory;
        static string TempFile = Path.Combine(Dir, "temperatures.txt");
        static string NotesFile = Path.Combine(Dir, "notes.txt");
        static string TextFile = Path.Combine(Dir, "text.txt");
        static string NumberedFile = Path.Combine(Dir, "text_numbered.txt");
        static string ExpensesFile = Path.Combine(Dir, "expenses.txt");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine($"Папка з файлами: {Dir}\n");

            // Завдання 1 
            Console.WriteLine("=== Завдання 1: температури ===");
            double[] temps = { -4.5, -2.0, 3.1, 9.8, 15.2, 19.7, 21.4, 20.9, 15.6, 9.3, 2.8, -2.7 };
            SaveTemperatures(TempFile, temps);
            double[] loaded = LoadTemperatures(TempFile);
            Console.WriteLine("Записано: " + string.Join("; ", temps.Select(t => t.ToString(CultureInfo.InvariantCulture))));
            Console.WriteLine("Прочитано: " + string.Join("; ", loaded.Select(t => t.ToString(CultureInfo.InvariantCulture))));
            Console.WriteLine("Масиви збігаються: " + temps.SequenceEqual(loaded));

            // Завдання 2 
            Console.WriteLine("\n=== Завдання 2: нотатки ===");
            if (File.Exists(NotesFile)) File.Delete(NotesFile); // для чистого запуску демонстрації
            AppendNote(NotesFile, "Купити хліб");
            AppendNote(NotesFile, "Здати практичну роботу №6");
            AppendNote(NotesFile, "Зателефонувати викладачу");
            Console.WriteLine(File.ReadAllText(NotesFile, Encoding.UTF8));

            // Завдання 3
            Console.WriteLine("=== Завдання 3: CountLines ===");
            // Файл із порожніми рядками (у тому числі останнім)
            File.WriteAllText(TextFile,
                "перший рядок\n\nдругий рядок\nтретій рядок\n\n", Encoding.UTF8);
            ReportCount(TextFile);
            ReportCount(Path.Combine(Dir, "nonexistent.txt"));

            // Завдання 4
            Console.WriteLine("\n=== Завдання 4: CopyWithNumbers ===");
            CopyWithNumbers(TextFile, NumberedFile);
            Console.WriteLine(File.ReadAllText(NumberedFile, Encoding.UTF8));

            //  Завдання 5
            Console.WriteLine("=== Завдання 5: облік витрат ===");
            File.WriteAllText(ExpensesFile, "", Encoding.UTF8); // починаємо з чистого файлу
            AddExpense(ExpensesFile, "03.10", "продукти", 247.80m);
            AddExpense(ExpensesFile, "05.10", "транспорт", 60m);
            AddExpense(ExpensesFile, "07.10", "продукти", 312.45m);
            AddExpense(ExpensesFile, "09.10", "розваги", 450m);
            AddExpense(ExpensesFile, "11.10", "транспорт", 120m);
            AddExpense(ExpensesFile, "14.10", "продукти", 198.30m);
            AddExpense(ExpensesFile, "16.10", "комуналка", 1850.50m);
            AddExpense(ExpensesFile, "19.10", "розваги", 230m);
            AddExpense(ExpensesFile, "22.10", "продукти", 405.15m);
            AddExpense(ExpensesFile, "25.10", "транспорт", 90m);
            AddExpense(ExpensesFile, "27.10", "комуналка", 320m);
            // Зіпсовані рядки та порожній рядок — для перевірки стійкості
            File.AppendAllText(ExpensesFile, "30.10;кава;багато\n", Encoding.UTF8);
            File.AppendAllText(ExpensesFile, "тільки два;поля\n", Encoding.UTF8);
            File.AppendAllText(ExpensesFile, "\n", Encoding.UTF8);
            File.AppendAllText(ExpensesFile, "28.10;розваги;99,90\n", Encoding.UTF8); // кома в сумі

            Console.WriteLine("Вміст файлу:");
            Console.WriteLine(File.ReadAllText(ExpensesFile, Encoding.UTF8));
            decimal food = TotalByCategory(ExpensesFile, "продукти");
            Console.WriteLine($"Сума по категорії «продукти»: {food:F2}\n");
            MonthlyReport(ExpensesFile);

            // ---------- Самостійні ----------
            Console.WriteLine("\n=== Самостійне 1: LongestLine ===");
            LongestLine(ExpensesFile);

            Console.WriteLine("\n=== Самостійне 2: MergeFiles ===");
            string merged = Path.Combine(Dir, "merged.txt");
            MergeFiles(new[] { TextFile, NotesFile, Path.Combine(Dir, "missing1.txt"), Path.Combine(Dir, "missing2.txt") }, merged);
            Console.WriteLine(File.ReadAllText(merged, Encoding.UTF8));

            Console.WriteLine("=== Самостійне 3: WordFrequency ===");
            string words = Path.Combine(Dir, "words.txt");
            File.WriteAllText(words,
                "Мама мила раму. Мама, мама! Рама чиста, а мама втомилася.\n" +
                "Мила рама — мила мама. Раму мила, а потім і подвір'я мила.\n", Encoding.UTF8);
            WordFrequency(words);
        }

        //Допоміжний метод для Завдання 3
        static void ReportCount(string path)
        {
            int n = CountLines(path);
            if (n == -1) Console.WriteLine($"Файл не знайдено: {path}");
            else Console.WriteLine($"Непорожніх рядків: {n}");
        }

        //Завдання 1
        // Записує кожну температуру з нового рядка (InvariantCulture — завжди крапка)
        static void SaveTemperatures(string path, double[] values)
        {
            string[] lines = new string[values.Length];
            for (int i = 0; i < values.Length; i++)
                lines[i] = values[i].ToString(CultureInfo.InvariantCulture);
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        // Читає температури назад; якщо файлу немає — повертає порожній масив
        static double[] LoadTemperatures(string path)
        {
            if (!File.Exists(path)) return new double[0];
            List<double> result = new List<double>();
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (line.Trim().Length == 0) continue; // порожні рядки пропускаємо
                result.Add(double.Parse(line.Trim(), CultureInfo.InvariantCulture));
            }
            return result.ToArray();
        }

        // Завдання 2 
        // Дописує нотатку з датою й часом; AppendAllText сам створює файл, якщо його немає
        static void AppendNote(string path, string text)
        {
            string stamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            File.AppendAllText(path, $"{stamp} — {text}{Environment.NewLine}", Encoding.UTF8);
        }

        //Завдання 3
        // Кількість непорожніх рядків; -1, якщо файлу немає (нічого не виводить)
        static int CountLines(string path)
        {
            if (!File.Exists(path)) return -1;
            int count = 0;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                if (line.Trim().Length > 0) count++;
            return count;
        }

        //Завдання 4
        // Копія файлу з нумерацією; порожні рядки переносимо, але не нумеруємо
        static void CopyWithNumbers(string source, string target)
        {
            if (!File.Exists(source))
            {
                Console.WriteLine($"Джерело не знайдено: {source}");
                return;
            }
            string[] lines = File.ReadAllLines(source, Encoding.UTF8);
            List<string> output = new List<string>();
            int number = 0;
            foreach (string line in lines)
            {
                if (line.Trim().Length == 0)
                {
                    output.Add(line);
                }
                else
                {
                    number++;
                    output.Add($"{number}. {line}");
                }
            }
            File.WriteAllLines(target, output, Encoding.UTF8);
        }

        //Завдання 5
        // Дописує витрату у форматі дата;категорія;сума (сума з комою, як у умові)
        static void AddExpense(string path, string date, string category, decimal amount)
        {
            string sum = amount.ToString("F2", CultureInfo.InvariantCulture).Replace('.', ',');
            try
            {
                using (StreamWriter writer = new StreamWriter(path, true, Encoding.UTF8))
                {
                    writer.WriteLine($"{date};{category};{sum}");
                }
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
            }
        }

        // Розбирає рядок витрати; false — рядок зіпсований
        static bool TryParseExpense(string line, out string category, out decimal amount)
        {
            category = null;
            amount = 0;
            string[] parts = line.Split(';');
            if (parts.Length != 3) return false;
            category = parts[1].Trim();
            if (category.Length == 0) return false;
            // Кома в сумі -> крапка, щоб розбір не залежав від локалі
            string raw = parts[2].Trim().Replace(',', '.');
            return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }

        // Сума по одній категорії (регістр не важливий)
        static decimal TotalByCategory(string path, string category)
        {
            if (!File.Exists(path)) return 0;
            decimal total = 0;
            int lineNo = 0;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                lineNo++;
                if (line.Length == 0) continue;
                if (!TryParseExpense(line, out string cat, out decimal amount))
                {
                    Console.WriteLine($"  пропущено зіпсований рядок {lineNo}: {line}");
                    continue;
                }
                if (string.Equals(cat, category, StringComparison.OrdinalIgnoreCase))
                    total += amount;
            }
            return total;
        }

        // Таблиця «категорія — сума — частка» і загальний підсумок
        static void MonthlyReport(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл витрат не знайдено.");
                return;
            }
            Dictionary<string, decimal> byCategory = new Dictionary<string, decimal>();
            decimal total = 0;
            int lineNo = 0;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                lineNo++;
                if (line.Length == 0) continue;
                if (!TryParseExpense(line, out string cat, out decimal amount))
                {
                    Console.WriteLine($"  пропущено зіпсований рядок {lineNo}: {line}");
                    continue;
                }
                if (!byCategory.ContainsKey(cat)) byCategory[cat] = 0;
                byCategory[cat] += amount;
                total += amount;
            }

            Console.WriteLine($"{"Категорія",-12}{"Сума",12}{"Частка",10}");
            Console.WriteLine(new string('-', 34));
            foreach (var pair in byCategory.OrderByDescending(p => p.Value))
            {
                decimal share = total == 0 ? 0 : pair.Value * 100 / total;
                Console.WriteLine($"{pair.Key,-12}{pair.Value,12:F2}{share,9:F1}%");
            }
            Console.WriteLine(new string('-', 34));
            Console.WriteLine($"{"РАЗОМ",-12}{total,12:F2}{100,9:F1}%");
        }

        //1
        // Читаємо порядково через StreamReader: у пам'яті завжди лише один рядок
        static void LongestLine(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не знайдено.");
                return;
            }
            string longest = "";
            int longestNo = 0;
            int number = 0;
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    number++;
                    if (line.Length > longest.Length)
                    {
                        longest = line;
                        longestNo = number;
                    }
                }
            }
            Console.WriteLine($"Найдовший рядок №{longestNo} ({longest.Length} символів): {longest}");
        }

        // 2
        // Зливає файли в один; відсутні пропускає й наприкінці виводить їх список
        static void MergeFiles(string[] sources, string target)
        {
            List<string> skipped = new List<string>();
            using (StreamWriter writer = new StreamWriter(target, false, Encoding.UTF8))
            {
                foreach (string src in sources)
                {
                    if (!File.Exists(src))
                    {
                        skipped.Add(src);
                        continue;
                    }
                    writer.WriteLine($"===== {Path.GetFileName(src)} =====");
                    using (StreamReader reader = new StreamReader(src, Encoding.UTF8))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                            writer.WriteLine(line);
                    }
                }
            }
            if (skipped.Count > 0)
            {
                Console.WriteLine("Пропущено (файлів немає):");
                foreach (string s in skipped) Console.WriteLine("  " + s);
            }
        }

        // 3
        // Dictionary<string,int> дає пошук слова за ключем за O(1);
        static void WordFrequency(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не знайдено.");
                return;
            }
            Dictionary<string, int> freq = new Dictionary<string, int>();
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Розділяємо за будь-яким символом, що не є літерою, цифрою чи апострофом
                    string[] words = line.Split(
                        line.Where(c => !char.IsLetterOrDigit(c) && c != '\'' && c != '’').Distinct().ToArray(),
                        StringSplitOptions.RemoveEmptyEntries);
                    foreach (string w in words)
                    {
                        string key = w.ToLowerInvariant();
                        freq[key] = freq.TryGetValue(key, out int n) ? n + 1 : 1;
                    }
                }
            }
            foreach (var pair in freq.OrderByDescending(p => p.Value).ThenBy(p => p.Key).Take(10))
                Console.WriteLine($"{pair.Key,-12}{pair.Value}");
        }
    }
}