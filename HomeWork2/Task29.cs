// namespace HomeWork2;
// internal static class Task29
// {
//     public static void Solve(FastInput input, FastOutput output)
//     {
//         byte[] text = new byte[5000]; int n = input.Token(ref text);
//         int[] order = SuffixArray.Build(text, n), lcp = SuffixArray.Lcp(text, n, order);
//         long answer = (long)n * (n + 1) / 2;
//         // Каждый суффикс добавляет все свои префиксы, кроме уже встречавшихся.
//         for (int i = 1; i <= n; i++) answer -= lcp[i];
//         output.Line(answer);
//     }
// }
