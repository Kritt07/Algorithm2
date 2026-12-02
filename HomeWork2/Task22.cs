namespace HomeWork2;
internal static class Task22
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int count = (int)input.Number(), common = 0;
        byte[] packed = new byte[1024], prefix = new byte[100000], decoded = new byte[100000];
        int[] starts = new int[1024], repeats = new int[1024];
        for (int line = 0; line < count; line++)
        {
            int length = input.Token(ref packed), size = 0, depth = 0;
            if (line > 0 && common == 0) continue;
            for (int i = 0; i < length; i++)
            {
                int c = packed[i];
                if (c >= 'a' && c <= 'z') decoded[size++] = (byte)c;
                else if (c >= '1' && c <= '9')
                {
                    if (depth == starts.Length)
                    {
                        int[] a = new int[depth * 2], b = new int[depth * 2];
                        for (int j = 0; j < depth; j++) { a[j] = starts[j]; b[j] = repeats[j]; }
                        starts = a; repeats = b;
                    }
                    starts[depth] = size; repeats[depth++] = c - '0'; i++; // Пропуск '['.
                }
                else if (c == ']')
                {
                    depth--; int start = starts[depth], block = size - start;
                    for (int r = 1; r < repeats[depth]; r++)
                        for (int j = 0; j < block; j++) decoded[size++] = decoded[start + j];
                }
            }
            if (line == 0) { common = size; for (int i = 0; i < size; i++) prefix[i] = decoded[i]; }
            else
            {
                if (size < common) common = size;
                int i = 0; while (i < common && prefix[i] == decoded[i]) i++;
                common = i;
            }
        }
        for (int i = 0; i < common; i++) output.Byte(prefix[i]); output.Byte('\n');
    }
}
