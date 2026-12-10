namespace HomeWork2;
internal static class Task07
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int n = (int)input.Number();
        int m = (int)input.Number();
        long[] prefix = new long[n];

        long sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += input.Number();
            prefix[i] = sum;
        }

        for (int q = 0; q < m; q++)
        {
            int type = (int)input.Number();
            int index = (int)input.Number();
            long value = input.Number();
            long before = index == 0 ? 0 : prefix[index - 1];

            if (type == 1)
                output.Line(prefix[(int)value] - before);
            else
            {
                long oldValue = prefix[index] - before;
                long delta = value - oldValue;
                if (delta == 0) continue;
                for (int i = index; i < n; i++) prefix[i] += delta;
            }
        }
    }
}
