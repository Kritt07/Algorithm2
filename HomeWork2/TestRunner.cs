using System.Diagnostics;
using System.Text;

namespace HomeWork2;

internal sealed record TestCase(string Name, string Input, string Expected, Func<string, bool>? Accept = null);

internal static class TestRunner
{
    private static string Display(string answer)
    {
        if (answer.Length == 0) return "(пусто)";
        if (answer.Length > 120)
            answer = $"{answer[..65]} … {answer[^32..]} ({answer.Length} символов)";
        return answer.Replace("\n", " | ");
    }

    public static int Run(string task, Action<FastInput, FastOutput> solve)
    {
        int total = 0, passed = 0;
        Console.WriteLine($"Задача {task}. Память — выделения .NET при выполнении решения, включая ввод и вывод.");
        foreach (var test in BoundaryTests.For(task))
        {
            total++;
            using var source = new MemoryStream(Encoding.ASCII.GetBytes(test.Input));
            using var target = new MemoryStream();
            var timer = new Stopwatch();
            long before = GC.GetAllocatedBytesForCurrentThread();
            string? error = null;
            timer.Start();
            try
            {
                var output = new FastOutput(target);
                solve(new FastInput(source), output);
                output.Flush();
            }
            catch (Exception ex) { error = ex.Message; }
            timer.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            string actual = Encoding.ASCII.GetString(target.GetBuffer(), 0, (int)target.Length);
            // Убираем один завершающий перевод строки, сохраняя лишние строки.
            string answer = actual.EndsWith('\n') ? actual[..^1] : actual;
            bool correctOutput = test.Accept?.Invoke(answer) ?? (test.Expected.Length == 0
                ? actual == (task == "22" ? "\n" : "")
                : answer == test.Expected);
            bool ok = error == null && correctOutput;
            if (ok) passed++;
            Console.WriteLine($"Тест {total}. {test.Name} | {timer.Elapsed.TotalMilliseconds:F3} мс | {allocated:N0} байт | Ответ: {Display(answer)} | {(ok ? "ВЕРНО" : "ОШИБКА")}");
            if (!ok) Console.WriteLine($"  Ожидалось: {Display(test.Expected)} {error}");
        }
        Console.WriteLine($"Пройдено: {passed} из {total}");
        return total == passed ? 0 : 1;
    }
}
