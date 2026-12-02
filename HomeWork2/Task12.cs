namespace HomeWork2;
internal static class Task12
{
    public static void Solve(FastInput input, FastOutput output)
    {
        byte[] text = new byte[16384]; int n = input.Token(ref text);
        int[] order = SuffixArray.Build(text, n), lcp = SuffixArray.Lcp(text, n, order);
        int[] stack = new int[n + 1]; int top = 0;
        long best = n; // Вся строка встречается один раз.
        for (int i = 1; i <= n + 1; i++)
        {
            int height = i <= n ? lcp[i] : 0;
            while (top > 0 && lcp[stack[top - 1]] >= height)
            {
                int h = lcp[stack[--top]], left = top == 0 ? 0 : stack[top - 1];
                // w соседних LCP соответствуют w + 1 вхождениям.
                long weight = (long)h * (i - left);
                if (weight > best) best = weight;
            }
            if (i <= n) stack[top++] = i;
        }
        output.Line(best);
    }
}
