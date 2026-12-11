namespace HomeWork2;

internal static class Task12
{
    public static void Solve(FastInput input, FastOutput output)
    {
        string text = input.ReadString();
        int n = text.Length;

        // Для одинаковых букв максимум len * (n - len + 1) достигается в середине.
        int i = 1;
        while (i < n && text[i] == text[0]) i++;
        if (i >= n)
        {
            output.Line((n + 1L) * (n + 1L) / 4);
            return;
        }

        var table = new HashTable(n);
        long best = n; // Вся строка встречается один раз.
        for (int len = 1; len < n; len++)
        {
            table.Clear();

            for (int start = 0; start <= n - len; start++)
                table.Add(text.Substring(start, len));

            int count = table.GetMax();
            best = Math.Max(best, (long)len * count);
            // У любой повторяющейся строки повторяется и её префикс.
            if (count == 1) break;
        }
        output.Line(best);
    }

    private class HashTable
    {
        private class Node
        {
            public string Key = "";
            public int Count = 1;
            public Node? Next;
        }

        private readonly Node?[] table;

        public HashTable(int capacity)
        {
            table = new Node?[capacity];
        }

        public void Clear()
        {
            Array.Clear(table);
        }

        private int Hash(string key)
        {
            ulong hash = 0;

            foreach (char c in key)
                hash = unchecked(hash * 31 + c);

            return (int)(hash % (ulong)table.Length);
        }

        public void Add(string key)
        {
            int index = Hash(key);

            // При коллизии проверяем каждую подстроку в цепочке.
            for (Node? node = table[index]; node != null; node = node.Next)
            {
                if (node.Key == key)
                {
                    node.Count++;
                    return;
                }
            }

            // Новый узел с Count = 1 становится первым в цепочке.
            table[index] = new Node { Key = key, Next = table[index] };
        }

        public int GetMax()
        {
            int max = 0;
            foreach (Node? first in table)
                for (Node? node = first; node != null; node = node.Next)
                    max = Math.Max(max, node.Count);

            return max;
        }
    }
}
