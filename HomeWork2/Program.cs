namespace HomeWork2;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Write("Номер задачи (2, 6, 7, 12, 15, 18, 19, 22, 24, 29): ");
            args = [Console.ReadLine()?.Trim() ?? ""];
        }
        Action<FastInput, FastOutput>? solve = args[0] switch
        {
            "2" => Task02.Solve, "6" => Task06.Solve, "7" => Task07.Solve,
            "12" => Task12.Solve, "15" => Task15.Solve, "18" => Task18.Solve,
            "19" => Task19.Solve, "22" => Task22.Solve, "24" => Task24.Solve,
            /* "29" => Task29.Solve, */ _ => null
        };
        if (solve == null)
        {
            Console.Error.WriteLine("Неизвестный номер задачи.");
            return 1;
        }
        if (args.Length == 1) return TestRunner.Run(args[0], solve);

        bool files = args[0] == "6" && args[1] == "--files";
        if (args.Length != 2 || (!files && args[1] != "--solve"))
        {
            Console.Error.WriteLine("Для ручного ввода укажите --solve, для файлов задачи 6 используйте --files.");
            return 1;
        }
        using Stream source = files ? File.OpenRead("INPUT.TXT") : Console.OpenStandardInput();
        using Stream target = files ? File.Create("OUTPUT.TXT") : Console.OpenStandardOutput();
        var output = new FastOutput(target);
        solve(new FastInput(source), output);
        output.Flush();
        return 0;
    }
}
