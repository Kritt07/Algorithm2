namespace HomeWork2;
internal static class Task24
{
    public static void Solve(FastInput input, FastOutput output)
    {
        byte[] text = new byte[50]; int n = input.Token(ref text);
        int[] frequency = new int[26]; int best = 0;
        for (int i = 0; i < n; i++) frequency[text[i] - 'a']++;
        for (int i = 1; i < 26; i++) if (frequency[i] > frequency[best]) best = i;
        // Подстрока не может встречаться чаще своего первого символа.
        output.Byte('a' + best); output.Byte('\n');
    }
}
