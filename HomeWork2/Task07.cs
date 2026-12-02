namespace HomeWork2;
internal static class Task07
{
    private static long Prefix(long[] tree, int count)
    {
        long sum = 0;
        for (int i = count; i > 0; i -= i & -i) sum += tree[i];
        return sum;
    }
    public static void Solve(FastInput input, FastOutput output)
    {
        int n = (int)input.Number(), m = (int)input.Number();
        long[] values = new long[n], tree = new long[n + 1];
        // Линейное построение дерева Фенвика.
        for (int i = 1; i <= n; i++)
        {
            values[i - 1] = input.Number(); tree[i] += values[i - 1];
            int parent = i + (i & -i); if (parent <= n) tree[parent] += tree[i];
        }
        for (int q = 0; q < m; q++)
        {
            int type = (int)input.Number(), index = (int)input.Number(); long value = input.Number();
            if (type == 1) output.Line(Prefix(tree, (int)value + 1) - Prefix(tree, index));
            else
            {
                long delta = value - values[index]; values[index] = value;
                for (int i = index + 1; i <= n; i += i & -i) tree[i] += delta;
            }
        }
    }
}
