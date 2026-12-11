using System;
using System.IO;
namespace HomeWork2;

// Библиотека используется только для обмена байтами с потоком.
// Разбор чисел, рост массивов и форматирование выполнены вручную.
internal sealed class FastInput
{
    private readonly Stream stream;
    private readonly byte[] buffer = new byte[65536];
    private int position, count;
    public FastInput(Stream stream) { this.stream = stream; }
    public int Read()
    {
        if (position == count)
        {
            count = stream.Read(buffer, 0, buffer.Length); position = 0;
            if (count == 0) return -1;
        }
        return buffer[position++];
    }
    public long Number()
    {
        int c; do { c = Read(); } while (c >= 0 && c <= 32);
        if (c < 0) throw new EndOfStreamException();
        long value = 0;
        while (c > 32) { value = value * 10 + c - '0'; c = Read(); }
        return value;
    }
    public int Token(ref byte[] data)
    {
        int c, length = 0; do { c = Read(); } while (c >= 0 && c <= 32);
        if (c < 0) throw new EndOfStreamException();
        while (c > 32)
        {
            if (length == data.Length)
            {
                byte[] next = new byte[data.Length == 0 ? 16 : data.Length * 2];
                for (int i = 0; i < length; i++) next[i] = data[i];
                data = next;
            }
            data[length++] = (byte)c; c = Read();
        }
        return length;
    }
    public string ReadString()
    {
        byte[] data = new byte[16384];
        int length = Token(ref data);

        return System.Text.Encoding.ASCII.GetString(data, 0, length);
    }
}
internal sealed class FastOutput
{
    private readonly Stream stream;
    private readonly byte[] buffer = new byte[65536], digits = new byte[20];
    private int count;
    public FastOutput(Stream stream) { this.stream = stream; }
    public void Byte(int c) { if (count == buffer.Length) Flush(); buffer[count++] = (byte)c; }
    public void Number(long value)
    {
        int n = 0;
        do { digits[n++] = (byte)('0' + value % 10); value /= 10; } while (value > 0);
        while (n > 0) Byte(digits[--n]);
    }
    public void Line(long value) { Number(value); Byte('\n'); }
    public void None() { Byte('N'); Byte('o'); Byte('n'); Byte('e'); Byte('\n'); }
    public void Flush() { stream.Write(buffer, 0, count); count = 0; }
}
