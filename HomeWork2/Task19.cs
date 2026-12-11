namespace HomeWork2;

internal static class Task19
{
    public static void Solve(FastInput input, FastOutput output)
    {
        // По формату ввода сначала идут длины. Дальше используем s.Length и t.Length.
        input.Number();
        input.Number();

        string s = input.ReadString();
        string t = input.ReadString();

        output.Line(CountTriples(s, t));
    }

    internal static long CountTriples(string s, string t)
    {
        int extraLength = t.Length - s.Length;

        // До начала y символы совпадают без сдвига.
        // Первое несовпадение ограничивает конец первой копии y.
        int right = 0;
        while (right < s.Length && s[right] == t[right])
            right++;

        // Последняя копия y и остаток строки совпадают со сдвигом.
        // Ищем самую левую позицию, с которой это верно.
        int left = s.Length;
        while (left > 0 && s[left - 1] == t[left - 1 + extraLength])
            left--;

        int available = right - left;
        if (available <= 0)
            return 0;

        // Внутри [left, right) выполняется t[i] == t[i + extraLength].
        // При сдвиге начала на один символ добавленный блок циклически
        // сдвигается. Длины его повторяющихся частей остаются теми же.
        // Поэтому достаточно проверить один блок длины extraLength.
        int[] prefix = BuildPrefixFunction(t, left, extraLength);

        long answer = 0;

        // Граница блока — его собственный префикс, совпадающий с суффиксом.
        // Каждой границе длины b соответствует период extraLength - b.
        int border = prefix[extraLength - 1];

        while (true)
        {
            int period = extraLength - border;

            // Периоды перебираются по возрастанию.
            if (period > available)
                break;

            // Блок должен состоять из целого числа копий y.
            if (extraLength % period == 0)
                // Начало y можно выбрать от left до right - period включительно.
                answer += available - period + 1;

            // Пустая граница даёт период, равный длине всего блока.
            if (border == 0)
                break;

            // Переход КМП к следующей, более короткой границе.
            border = prefix[border - 1];
        }

        return answer;
    }

    private static int[] BuildPrefixFunction(string text, int start, int length)
    {
        // Работаем прямо в исходной строке, без копирования блока.
        int[] prefix = new int[length];

        for (int i = 1; i < length; i++)
        {
            int matched = prefix[i - 1];
            char current = text[start + i];

            // Если продолжить совпадение нельзя, пробуем более короткое.
            while (matched > 0 && current != text[start + matched])
                matched = prefix[matched - 1];

            if (current == text[start + matched])
                matched++;

            prefix[i] = matched;
        }

        return prefix;
    }
}
