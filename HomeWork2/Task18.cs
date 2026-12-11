namespace HomeWork2;

internal static class Task18
{
    public static void Solve(FastInput input, FastOutput output)
    {
        int queries = (int)input.Number();
        var table = new HashTable(Math.Clamp(queries, 1, 262144));

        for (int q = 0; q < queries; q++)
        {
            string command = input.ReadString();
            int key = (int)input.Number();

            if (command == "put")
            {
                table.Put(key, (int)input.Number());
                continue;
            }

            int value;
            bool found = command == "delete"
                ? table.Remove(key, out value)
                : table.TryGetValue(key, out value);

            if (found) output.Line(value);
            else output.None();
        }
    }

    private class HashTable
    {
        private class Node
        {
            public int Key;
            public int Value;
            public Node? Next;
        }

        private readonly Node?[] table;

        public HashTable(int capacity)
        {
            table = new Node?[capacity];
        }

        private int Hash(int key)
        {
            return key % table.Length;
        }

        public void Put(int key, int value)
        {
            int index = Hash(key);
            for (Node? node = table[index]; node != null; node = node.Next)
            {
                if (node.Key == key)
                {
                    node.Value = value;
                    return;
                }
            }

            table[index] = new Node { Key = key, Value = value, Next = table[index] };
        }

        public bool TryGetValue(int key, out int value)
        {
            for (Node? node = table[Hash(key)]; node != null; node = node.Next)
            {
                if (node.Key == key)
                {
                    value = node.Value;
                    return true;
                }
            }

            value = 0;
            return false;
        }

        public bool Remove(int key, out int value)
        {
            int index = Hash(key);
            Node? previous = null;
            for (Node? node = table[index]; node != null; node = node.Next)
            {
                if (node.Key == key)
                {
                    if (previous == null) table[index] = node.Next;
                    else previous.Next = node.Next;

                    value = node.Value;
                    return true;
                }
                previous = node;
            }

            value = 0;
            return false;
        }
    }
}
