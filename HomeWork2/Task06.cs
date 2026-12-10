namespace HomeWork2;
internal static class Task06
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int n = (int)input.Number();
        int low = 0;
        int high = 0;
        int[] pages = new int[n];

        for (int i = 0; i < n; i++)
        {
            pages[i] = (int)input.Number();
            high += pages[i];
            if (pages[i] > low) low = pages[i];
        }

        int k = (int)input.Number();

        // Проверка границы жадно использует минимальное число томов.
        while (low < high)
        {
            int middle = low + (high - low) / 2;
            int volumes = 1;
            int sum = 0;

            for (int i = 0; i < n; i++)
            {
                if (sum + pages[i] > middle) { volumes++; sum = 0; }
                sum += pages[i];
            }

            if (volumes <= k) high = middle;
            else low = middle + 1;
        }

        output.Line(low);
    }
}
