namespace HomeWork2;
internal static class Task24
{
    public static void Solve(FastInput input, FastOutput output)
    {
        string text = input.ReadString();
        int[] frequency = new int[26];
        int best = 0;

        foreach (char letter in text)
            frequency[letter - 'a']++;

        for (int i = 1; i < 26; i++)
            if (frequency[i] > frequency[best])
                best = i;

        // Подстрока не может встречаться чаще своего первого символа.
        output.Byte('a' + best);
        output.Byte('\n');
    }
}
