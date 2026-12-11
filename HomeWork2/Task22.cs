namespace HomeWork2;

internal static class Task22
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int count = (int)input.Number();
        string prefix = string.Empty;

        for (int line = 0; line < count; line++)
        {
            string packed = input.ReadString();
            if (line > 0 && prefix.Length == 0) continue;

            string value = Decode(packed);
            prefix = line == 0 ? value : CommonPrefix(prefix, value);
        }

        foreach (char letter in prefix) output.Byte(letter);
        output.Byte('\n');
    }

    private static string CommonPrefix(string prefix, string value)
    {
        int matched = 0;
        while (matched < prefix.Length && matched < value.Length && prefix[matched] == value[matched])
            matched++;
        return prefix[..matched];
    }

    private static string Decode(string packed)
    {
        var decoded = new System.Text.StringBuilder();
        var blocks = new (int Start, int Copies)[packed.Length / 3];
        int depth = 0;
        for (int i = 0; i < packed.Length; i++)
        {
            char symbol = packed[i];
            if (symbol >= 'a' && symbol <= 'z')
                decoded.Append(symbol);
            else if (symbol >= '1' && symbol <= '9')
            {
                blocks[depth++] = (decoded.Length, symbol - '0');
                i++; // Пропускаем открывающую скобку.
            }
            else if (symbol == ']')
            {
                var (start, copies) = blocks[--depth];
                if (copies == 1) continue;

                string block = decoded.ToString(start, decoded.Length - start);
                for (int copy = 1; copy < copies; copy++)
                    decoded.Append(block);
            }
        }
        return decoded.ToString();
    }
}
