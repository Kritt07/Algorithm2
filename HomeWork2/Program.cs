using System;
using System.IO;
namespace HomeWork2;
internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0) { Console.Error.WriteLine("Укажите задачу: 2, 6, 7, 12, 15, 18, 19, 22, 24, 29; для задачи 6 доступен --files."); return 1; }
        bool files = args.Length > 1 && args[1] == "--files" && args[0] == "6";
        using Stream source = files ? File.OpenRead("INPUT.TXT") : Console.OpenStandardInput();
        using Stream target = files ? File.Create("OUTPUT.TXT") : Console.OpenStandardOutput();
        var input = new FastInput(source); var output = new FastOutput(target);
        switch (args[0])
        {
            case "2": Task02.Solve(input, output); break;
            case "6": Task06.Solve(input, output); break;
            case "7": Task07.Solve(input, output); break;
            case "12": Task12.Solve(input, output); break;
            case "15": Task15.Solve(input, output); break;
            case "18": Task18.Solve(input, output); break;
            case "19": Task19.Solve(input, output); break;
            case "22": Task22.Solve(input, output); break;
            case "24": Task24.Solve(input, output); break;
            case "29": Task29.Solve(input, output); break;
            default: Console.Error.WriteLine("Неизвестный номер задачи."); return 1;
        }
        output.Flush(); return 0;
    }
}
