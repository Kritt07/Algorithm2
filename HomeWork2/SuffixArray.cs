namespace HomeWork2;
internal static class SuffixArray
{
    // Сортировка циклических сдвигов с уникальным нулевым терминатором.
    // На каждой итерации пары классов сортируются подсчётом за O(n).
    public static int[] Build(byte[] text, int length)
    {
        int n = length + 1;
        int[] order = new int[n], rank = new int[n], shifted = new int[n], next = new int[n];
        int[] counts = new int[n > 256 ? n : 256];
        counts[0] = 1;
        for (int i = 0; i < length; i++) counts[text[i]]++;
        for (int i = 1; i < 256; i++) counts[i] += counts[i - 1];
        order[0] = length;
        for (int i = length - 1; i >= 0; i--) order[--counts[text[i]]] = i;
        int classes = 1;
        for (int i = 1; i < n; i++)
        {
            int current = order[i] == length ? 0 : text[order[i]];
            int previous = order[i - 1] == length ? 0 : text[order[i - 1]];
            if (current != previous) classes++;
            rank[order[i]] = classes - 1;
        }
        for (int width = 1; width < n && classes < n; width *= 2)
        {
            for (int i = 0; i < classes; i++) counts[i] = 0;
            for (int i = 0; i < n; i++)
            {
                shifted[i] = order[i] - width;
                if (shifted[i] < 0) shifted[i] += n;
                counts[rank[shifted[i]]]++;
            }
            for (int i = 1; i < classes; i++) counts[i] += counts[i - 1];
            for (int i = n - 1; i >= 0; i--) order[--counts[rank[shifted[i]]]] = shifted[i];
            int newClasses = 1; next[order[0]] = 0;
            for (int i = 1; i < n; i++)
            {
                int a = order[i], b = order[i - 1], a2 = a + width, b2 = b + width;
                if (a2 >= n) a2 -= n;
                if (b2 >= n) b2 -= n;
                if (rank[a] != rank[b] || rank[a2] != rank[b2]) newClasses++;
                next[a] = newClasses - 1;
            }
            int[] swap = rank; rank = next; next = swap; classes = newClasses;
        }
        return order;
    }
    // Алгоритм Касаи: LCP соседних суффиксов за линейное время.
    public static int[] Lcp(byte[] text, int n, int[] order)
    {
        int[] rank = new int[n + 1], lcp = new int[n + 1];
        for (int i = 0; i <= n; i++) rank[order[i]] = i;
        int common = 0;
        for (int i = 0; i < n; i++)
        {
            int r = rank[i], j = order[r - 1];
            while (i + common < n && j + common < n && text[i + common] == text[j + common]) common++;
            lcp[r] = common;
            if (common > 0) common--;
        }
        return lcp;
    }
}
