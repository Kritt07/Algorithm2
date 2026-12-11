namespace HomeWork2;

internal static class Task15
{
    // Каждый элемент хранит 9 цифр. Младшие цифры идут первыми.
    private const long Base = 1_000_000_000;
    private const int Limbs = 7;

    // result = number * multiplier + add. Можно записывать результат в сам number.
    private static void MultiplyAdd(long[] number, int multiplier, int add, long[] result)
    {
        long carry = add;
        for (int i = 0; i < Limbs; i++)
        {
            long value = number[i] * multiplier + carry;
            result[i] = value % Base;
            carry = value / Base;
        }
    }

    private static bool Greater(long[] a, long[] b)
    {
        for (int i = Limbs - 1; i >= 0; i--)
            if (a[i] != b[i]) return a[i] > b[i];
        return false;
    }

    private static void Subtract(long[] a, long[] b)
    {
        long borrow = 0;
        for (int i = 0; i < Limbs; i++)
        {
            a[i] -= b[i] + borrow;
            borrow = a[i] < 0 ? 1 : 0;
            if (borrow == 1) a[i] += Base;
        }
    }

    private static bool Square(byte[] digits, int length, long[] root, long[] remainder, long[] trial)
    {
        Array.Clear(root);
        Array.Clear(remainder);

        int position = 0;
        while (position < length)
        {
            // При нечётной длине первая группа состоит из одной цифры.
            int pair = digits[position++] - '0';
            if ((length - position) % 2 == 1)
                pair = pair * 10 + digits[position++] - '0';

            // Сносим пару цифр к остатку.
            MultiplyAdd(remainder, 100, pair, remainder);

            // Ищем наибольшую цифру d, для которой (20 * root + d) * d <= remainder.
            int d = 9;
            while (true)
            {
                MultiplyAdd(root, 20 * d, d * d, trial);
                if (!Greater(trial, remainder)) break;
                d--;
            }

            Subtract(remainder, trial);
            MultiplyAdd(root, 10, d, root);
        }

        for (int i = 0; i < Limbs; i++)
            if (remainder[i] != 0) return false;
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
