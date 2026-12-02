namespace HomeWork2;
internal static class Task18
{
    public static void Solve(FastInput input, FastOutput output)
    {
        const int capacity = 262144;
        int[] head = new int[capacity], keys = new int[100001], values = new int[100001], next = new int[100001];
        int used = 0, free = 0, queries = (int)input.Number(); byte[] command = new byte[6];
        for (int q = 0; q < queries; q++)
        {
            input.Token(ref command); int key = (int)input.Number();
            // Смешивание битов ключа перед выбором цепочки.
            uint hash = (uint)key;
            unchecked { hash ^= hash >> 16; hash *= 0x7feb352d; hash ^= hash >> 15; hash *= 0x846ca68b; hash ^= hash >> 16; }
            int bucket = (int)(hash & (capacity - 1)), previous = 0, node = head[bucket];
            while (node != 0 && keys[node] != key) { previous = node; node = next[node]; }
            if (command[0] == 'p')
            {
                int value = (int)input.Number();
                if (node == 0)
                {
                    // Удалённые узлы используются повторно.
                    if (free != 0) { node = free; free = next[free]; } else node = ++used;
                    keys[node] = key; next[node] = head[bucket]; head[bucket] = node;
                }
                values[node] = value;
            }
            else
            {
                if (node == 0) output.None(); else output.Line(values[node]);
                if (node != 0 && command[0] == 'd')
                {
                    if (previous == 0) head[bucket] = next[node]; else next[previous] = next[node];
                    next[node] = free; free = node;
                }
            }
        }
    }
}
