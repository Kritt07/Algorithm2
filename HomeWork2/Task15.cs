namespace HomeWork2;
internal static class Task15
{
    private const long Base = 1000000000;
    // 7 разрядов по 9 цифр достаточно: корень и остаток имеют не более 52 цифр.
    private const int Limbs = 7;
    private static void MultiplyAdd(long[] a, int multiplier, int add)
    {
        long carry = add;
        for (int i = 0; i < Limbs; i++) { long v = a[i] * multiplier + carry; a[i] = v % Base; carry = v / Base; }
    }
    private static void Trial(long[] root, int digit, long[] result)
    {
        long carry = digit * digit;
        for (int i = 0; i < Limbs; i++) { long v = root[i] * (200 * digit) + carry; result[i] = v % Base; carry = v / Base; }
    }
    private static int Compare(long[] a, long[] b)
    {
        for (int i = Limbs - 1; i >= 0; i--) if (a[i] != b[i]) return a[i] < b[i] ? -1 : 1;
        return 0;
    }
    private static bool Square(byte[] digits, int length, long[] root, long[] remainder, long[] trial)
    {
        for (int i = 0; i < Limbs; i++) { root[i] = 0; remainder[i] = 0; }
        int position = 0;
        // Корень столбиком в основании 100: приписываем четыре десятичные
        // цифры, выбираем d из [0,99], (200*root+d)*d <= remainder.
        int groupLength = length % 4;
        if (groupLength == 0) groupLength = 4;
        while (position < length)
        {
            int group = 0;
            for (int i = 0; i < groupLength; i++) group = group * 10 + digits[position++] - '0';
            groupLength = 4;
            MultiplyAdd(remainder, 10000, group);
            int highRoot = Limbs - 1;
            while (highRoot > 0 && root[highRoot] == 0) highRoot--;
            int low;
            if (highRoot == 0 && root[0] < 1000000)
            {
                low = 0; int high = 99;
                while (low < high)
                {
                    int middle = (low + high + 1) / 2; Trial(root, middle, trial);
                    if (Compare(trial, remainder) <= 0) low = middle; else high = middle - 1;
                }
            }
            else
            {
                // double даёт лишь оценку цифры; решение всегда проверяется
                // точными сравнениями, поэтому округление не влияет на ответ.
                double r = 0, q = 0;
                for (int i = Limbs - 1; i >= 0; i--) { r = r * Base + remainder[i]; q = q * Base + root[i]; }
                low = (int)(r / (200 * q)); if (low > 99) low = 99;
                Trial(root, low, trial);
                while (Compare(trial, remainder) > 0) { low--; Trial(root, low, trial); }
                while (low < 99)
                {
                    Trial(root, low + 1, trial);
                    if (Compare(trial, remainder) > 0) break;
                    low++;
                }
            }
            Trial(root, low, trial); long borrow = 0;
            for (int i = 0; i < Limbs; i++)
            {
                long v = remainder[i] - trial[i] - borrow; borrow = v < 0 ? 1 : 0;
                remainder[i] = v < 0 ? v + Base : v;
            }
            MultiplyAdd(root, 100, low);
        }
        for (int i = 0; i < Limbs; i++) if (remainder[i] != 0) return false;
        return true;
    }
    public static void Solve(FastInput input, FastOutput output)
    {
        const int modulus = 221760; // 64 * 9 * 5 * 7 * 11: отсев, но не доказательство.
        bool[] residues = new bool[modulus];
        for (long i = 0; i < modulus; i++) residues[i * i % modulus] = true;
        byte[] digits = new byte[100];
        long[] root = new long[Limbs], remainder = new long[Limbs], trial = new long[Limbs];
        int n = (int)input.Number();
        for (int index = 1; index <= n; index++)
        {
            int length = input.Token(ref digits), residue = 0;
            for (int j = 0; j < length; j++) residue = (residue * 10 + digits[j] - '0') % modulus;
            if (residues[residue] && Square(digits, length, root, remainder, trial)) output.Line(index);
        }
    }
}
