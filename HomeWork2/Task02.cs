namespace HomeWork2;
internal static class Task02
{
    // Собственная минимальная двоичная куча.
    private static void Down(long[] heap, int size, int i)
    {
        long value = heap[i];
        while (2 * i + 1 < size)
        {
            int child = 2 * i + 1;
            if (child + 1 < size && heap[child + 1] < heap[child]) child++;
            if (heap[child] >= value) break;
            heap[i] = heap[child];
            i = child;
        }
        heap[i] = value;
    }
    public static void Solve(FastInput input, FastOutput output)
    {
        int n = (int)input.Number();
        long[] heap = new long[n];
        for (int i = 0; i < n; i++) heap[i] = input.Number();
        for (int i = n / 2 - 1; i >= 0; i--) Down(heap, n, i);
        long cost = 0;

        while (n > 1)
        {
            long first = heap[0]; 
            heap[0] = heap[--n]; 
            Down(heap, n, 0);

            long merged = first + heap[0];
            cost += merged;
            heap[0] = merged;
            Down(heap, n, 0);
        }
        
        // Сумма капиталов равна комиссии в сотых долях: нет ошибок double.
        string commission = (cost / 100.0).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        foreach (char digit in commission) output.Byte(digit);
        output.Byte('\n');
    }
}
