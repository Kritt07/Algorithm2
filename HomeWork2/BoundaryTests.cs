using System.Numerics;
using System.Text;

namespace HomeWork2;

internal static class BoundaryTests
{
    internal static IEnumerable<TestCase> For(string task) => task switch
    {
        "2" => Brokers(), "6" => Novel(), "7" => Sums(), "12" => Weights(),
        "15" => Squares(), "18" => HashTable(), "19" => Pumping(),
        "22" => Packed(), "24" => Sandro(), "29" => Distinct(),
        _ => throw new ArgumentOutOfRangeException(nameof(task))
    };

    private static string Repeat(string value, int count) => string.Concat(Enumerable.Repeat(value, count));

    private static IEnumerable<TestCase> Brokers()
    {
        yield return new("Минимальные N и капиталы", "2\n1 1", "0.02");
        yield return new("Разные капиталы в обратном порядке", "5\n5 4 3 2 1", "0.33");
        yield return new("Сильно различающиеся капиталы", "3\n1 1000000 1", "10000.04");
        // Для равных весов листья оптимального дерева лежат на глубинах 19 и 20.
        long cost = (20L * 1000000 - ((1 << 20) - 1000000)) * 1000000;
        yield return new("Миллион максимальных капиталов", "1000000\n" + Repeat("1000000\n", 1000000), $"{cost / 100}.00");
    }

    private static IEnumerable<TestCase> Novel()
    {
        yield return new("Одна глава и один том", "1\n1\n1", "1");
        yield return new("Граница достигается точно", "4\n1 2 1 1\n3", "2");
        yield return new("Одна глава определяет ответ", "4\n1 100 1 1\n3", "100");
        string pages = "100\n" + Repeat("327 ", 99) + "394\n";
        yield return new("100 глав, 32767 страниц, один том", pages + "1", "32767");
        yield return new("По тому на главу", pages + "100", "394");
    }

    private static IEnumerable<TestCase> Sums()
    {
        string zeros = Repeat("0 ", 10);
        yield return new("Один запрос без вывода", $"10 1\n{zeros}\n2 0 0", "");
        yield return new("Крайние индексы, нули, рост и уменьшение", $"10 9\n{zeros}\n" +
            "1 0 9\n2 0 4294967295\n2 9 4294967295\n1 9 9\n1 0 9\n2 0 0\n1 0 0\n2 9 4294967295\n1 1 9",
            "0\n4294967295\n8589934590\n0\n4294967295");
        yield return new("Внутренний отрезок", "10 1\n1 2 3 4 5 6 7 8 9 10\n1 2 6", "25");
        yield return new("500000 элементов и запросов", "500000 500000\n" + Repeat("4294967295 ", 500000)
            + "\n" + Repeat("2 0 4294967295\n", 499999) + "1 0 499999", (500000L * uint.MaxValue).ToString());
    }

    private static IEnumerable<TestCase> Weights()
    {
        yield return new("Один символ", "z", "1");
        yield return new("Все буквы различны", "abcdefghijklmnopqrstuvwxyz", "26");
        yield return new("Перекрывающиеся вхождения", "aaaa", "6");
        yield return new("Несколько периодов", "aabaabaabaabaa", "24");
        const int n = 100001; // Верхняя граница в условии отсутствует.
        yield return new("Длинная строка, вес больше Int32", new string('a', n), (((n+1L)*(n+1))/4).ToString());
    }

    private static IEnumerable<TestCase> Squares()
    {
        yield return new("Минимальный набор и малые квадраты", "5\n1\n2\n3\n4\n9", "1\n4\n5");
        var root = BigInteger.Pow(10, 50) - 1;
        var square = root * root;
        yield return new("100 цифр, квадрат и соседи", $"5\n{square-1}\n{square}\n{square+1}\n{BigInteger.Pow(10,100)-1}\n10000", "2\n5");
        yield return new("Неквадрат с остатком квадрата", "5\n221761\n2\n3\n5\n8", "");
        // Проверяем одновременно предел количества и длины записи. Последняя запись проходит точную проверку.
        yield return new("Миллион 100-значных чисел", "1000000\n" + Repeat(new string('9', 100) + "\n", 999999) + square, "1000000");
        yield return new("Все числа являются квадратами", "5\n1\n100\n10000\n1000000\n100000000", "1\n2\n3\n4\n5");
    }

    private static IEnumerable<TestCase> HashTable()
    {
        yield return new("Единственный запрос к пустой таблице", "1\nget 0", "None");
        yield return new("Границы ключей и значений, обновление, повторное удаление",
            "8\nput 0 0\nget 0\nput 0 1000000000\nput 1000000000 0\ndelete 0\ndelete 0\nget 1000000000\nget 0", "0\n1000000000\nNone\n0\nNone");
        yield return new("Коллизия, удаление из середины и головы цепочки",
            "9\nput 934 1\nput 3625 2\nput 4871 3\ndelete 3625\nget 934\ndelete 4871\nget 934\ndelete 934\nget 3625", "2\n1\n3\n1\n1\nNone");
        var commands = new StringBuilder("1000000\n");
        var answers = new StringBuilder();
        for (int cycle = 0; cycle < 5; cycle++)
        {
            for (int i = 0; i < 100000; i++) commands.Append($"put {cycle*100000+i} {i}\n");
            for (int i = 0; i < 100000; i++)
            {
                commands.Append($"delete {cycle*100000+i}\n");
                answers.Append($"{i}\n");
            }
        }
        yield return new("100000 ключей, миллион команд и повторное использование ячеек", commands.ToString(), answers.ToString().TrimEnd('\n'));
    }

    private static IEnumerable<TestCase> Pumping()
    {
        yield return new("Обе внешние части пусты", "1 2\na\naa", "1");
        yield return new("Совпадений нет", "1 2\na\nbb", "0");
        yield return new("Повтор в начале", "3 4\nabc\naabc", "1");
        yield return new("Повтор в конце", "3 4\nabc\nabcc", "1");
        yield return new("Повтор внутри", "4 8\nabcd\nabcbcbcd", "1");
        yield return new("Квадратная разность длин, несколько делителей", "4 8\naaaa\naaaaaaaa", "8");
        yield return new("Нарушена периодичность", "3 6\nabc\nabxabc", "0");
        yield return new("Максимальная разность длин", "1 10000000\na\n" + new string('a',10000000), "1");
        yield return new("Максимальные длины, разность 1", "9999999 10000000\n" + new string('a',9999999) + "\n" + new string('a',10000000), "9999999");
    }

    private static IEnumerable<TestCase> Packed()
    {
        yield return new("Одна строка и один символ", "1\nz", "z");
        yield return new("Пустой общий префикс", "3\na\nb\n9[a]", "");
        yield return new("Вложенные блоки и более короткая строка", "3\n2[a2[b]]\nabbabb\nabba", "abba");
        yield return new("Различие на последнем символе", "2\n9[a]b\n9[a]c", new string('a',9));
        yield return new("Глубокая вложенность, множитель 1", "1\n" + Repeat("1[",10000) + "a" + new string(']',10000), "a");
        string packed = "2[5[2[5[2[5[2[5[2[5[a]]]]]]]]]]";
        yield return new("1000 строк, каждая распаковывается в 100000 букв", "1000\n" + Repeat(packed+"\n",1000), new string('a',100000));
    }

    private static IEnumerable<TestCase> Sandro()
    {
        foreach (string input in new[] {"z", new string('a',50), "abcdefghijklmnopqrstuvwxyz", "abab", "tebidohtebidoh"})
        {
            // Независимый эталон учитывает перекрытия и разрешает любой оптимальный ответ.
            var frequencies = new Dictionary<string,int>();
            for (int i = 0; i < input.Length; i++)
                for (int length = 1; i + length <= input.Length; length++)
                {
                    string part = input.Substring(i,length);
                    frequencies[part] = frequencies.GetValueOrDefault(part) + 1;
                }
            int maximum = frequencies.Values.Max();
            yield return new($"Оптимальная подстрока для {input}", input,
                frequencies.First(pair => pair.Value == maximum).Key,
                answer => frequencies.GetValueOrDefault(answer) == maximum);
        }
    }

    private static IEnumerable<TestCase> Distinct()
    {
        yield return new("Одна буква", "a", "1");
        yield return new("Все буквы различны", "abcdefghijklmnopqrstuvwxyz", "351");
        yield return new("Общие начала суффиксов", "aaba", "8");
        yield return new("5000 одинаковых букв", new string('z',5000), "5000");
        yield return new("5000 букв периода два", Repeat("ab",2500), "9999");
    }
}
