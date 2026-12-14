
namespace HomeWork2;

internal static class Task29
{
    public static void Solve(FastInput input, FastOutput output)
    {
        string text = input.ReadString();
        int[] pi = new int[text.Length];
        int total = 0;
        
        for (int end = 0; end < text.Length; end++)
        {
            int longest = 0;
            // Вычисляем префикс-функцию, читая очередной префикс справа налево.
            for (int i = 1; i <= end; i++)
            {
                int j = pi[i - 1];
                while (j > 0 && text[end - i] != text[end - j])
                    j = pi[j - 1];
                if (text[end - i] == text[end - j])
                    j++;
                pi[i] = j;
                longest = Math.Max(longest, j);
            }
            // Каждый суффикс длиннее longest встретился впервые.
            total += end + 1 - longest;
        }
        output.Line(total);
    }
}
