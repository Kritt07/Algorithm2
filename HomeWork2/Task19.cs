namespace HomeWork2;
internal static class Task19
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int n = (int)input.Number(), m = (int)input.Number(), difference = m - n;
        byte[] s = new byte[n], t = new byte[m]; input.Token(ref s); input.Token(ref t);
        int prefix = 0, suffix = 0;
        while (prefix < n && s[prefix] == t[prefix]) prefix++;
        while (suffix < n && s[n - suffix - 1] == t[m - suffix - 1]) suffix++;
        int start = n - suffix, size = m - start;
        if (start >= prefix) { output.Line(0); return; }
        // Для y длины p: p | (m-n), начало y лежит в [start, prefix-p].
        // Z[p] задаёт, насколько далеко продолжается период p от start.
        int[] z = new int[size]; int left = 0, right = 0;
        for (int i = 1; i < size; i++)
        {
            if (i < right) z[i] = z[i - left] < right - i ? z[i - left] : right - i;
            while (i + z[i] < size && t[start + z[i]] == t[start + i + z[i]]) z[i]++;
            if (i + z[i] > right) { left = i; right = i + z[i]; }
        }
        long answer = 0;
        for (int p = 1; p <= difference / p; p++)
        {
            if (difference % p != 0) continue;
            answer += Count(p, difference, prefix - start, z);
            if (p != difference / p) answer += Count(difference / p, difference, prefix - start, z);
        }
        output.Line(answer);
    }
    private static long Count(int period, int difference, int available, int[] z)
    {
        if (period > available || z[period] < difference) return 0;
        int byPrefix = available - period, byPeriod = z[period] - difference;
        return (byPrefix < byPeriod ? byPrefix : byPeriod) + 1L;
    }
}
