using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class MyVector<T>
{
    private T[] _items;
    private int _size;
    private int _capacity;
    private const int DefaultCapacity = 4;

    public MyVector()
    {
        _capacity = DefaultCapacity;
        _items = new T[_capacity];
        _size = 0;
    }

    public MyVector(int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
        _items = new T[_capacity];
        _size = 0;
    }

    public int Count => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size) throw new ArgumentOutOfRangeException(nameof(value));
            if (value != _capacity)
            {
                if (value > 0)
                {
                    T[] newItems = new T[value];
                    if (_size > 0)
                    {
                        Array.Copy(_items, 0, newItems, 0, _size);
                    }
                    _items = newItems;
                }
                else
                {
                    _items = Array.Empty<T>();
                }
                _capacity = value;
            }
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size) throw new ArgumentOutOfRangeException(nameof(index));
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _size) throw new ArgumentOutOfRangeException(nameof(index));
            _items[index] = value;
        }
    }

    public void Add(T item)
    {
        if (_size == _capacity) EnsureCapacity(_size + 1);
        _items[_size++] = item;
    }

    private void EnsureCapacity(int min)
    {
        if (_capacity < min)
        {
            int newCapacity = _capacity == 0 ? DefaultCapacity : _capacity * 2;
            if (newCapacity < min) newCapacity = min;
            Capacity = newCapacity;
        }
    }

    public void Clear()
    {
        if (_size > 0)
        {
            Array.Clear(_items, 0, _size);
            _size = 0;
        }
    }

    public bool Contains(T item)
    {
        if (item == null)
        {
            for (int i = 0; i < _size; i++)
            {
                if (_items[i] == null) return true;
            }
            return false;
        }
        else
        {
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _size; i++)
            {
                if (comparer.Equals(_items[i], item)) return true;
            }
            return false;
        }
    }

    public void ForEach(Action<T> action)
    {
        if (action == null) throw new ArgumentNullException(nameof(action));
        for (int i = 0; i < _size; i++)
        {
            action(_items[i]);
        }
    }
}

class Program
{
    static bool IsValidIPAddress(string str, int start, int end)
    {
        if (end - start + 1 < 7 || end - start + 1 > 15) return false;

        int dotCount = 0;
        int num = 0;
        int digitCount = 0;
        bool hasDigits = false;

        for (int i = start; i <= end; i++)
        {
            char c = str[i];

            if (c == '.')
            {
                if (!hasDigits || digitCount == 0) return false;

                if (num < 0 || num > 255) return false;

                dotCount++;
                num = 0;
                digitCount = 0;
                hasDigits = false;
            }
            else if (c >= '0' && c <= '9')
            {
                if (digitCount > 0 && num == 0) return false;

                num = num * 10 + (c - '0');
                digitCount++;
                hasDigits = true;

                if (num > 255) return false;
            }
            else
            {
                return false;
            }
        }

        if (dotCount != 3 || !hasDigits || digitCount == 0) return false;
        if (num < 0 || num > 255) return false;

        return true;
    }

    static bool IsOverlapping(string str, int start, int end)
    {
        if (start > 0)
        {
            char prevChar = str[start - 1];
            if ((prevChar >= '0' && prevChar <= '9') || prevChar == '.')
            {
                return true;
            }
        }

        if (end < str.Length - 1)
        {
            char nextChar = str[end + 1];
            if ((nextChar >= '0' && nextChar <= '9') || nextChar == '.')
            {
                return true;
            }
        }

        return false;
    }

    static void FindAllIPAddresses(string str, MyVector<string> result)
    {
        if (string.IsNullOrEmpty(str)) return;

        for (int i = 0; i < str.Length; i++)
        {
            for (int j = i + 6; j < str.Length && j - i + 1 <= 15; j++) // минимальная длина IP: 7, максимальная: 15
            {
                if (IsValidIPAddress(str, i, j))
                {
                    if (!IsOverlapping(str, i, j))
                    {
                        string ip = str.Substring(i, j - i + 1);
                        if (!result.Contains(ip))
                        {
                            result.Add(ip);
                        }
                    }
                }
            }
        }
    }

    static void Main(string[] args)
    {
        MyVector<string> lines = new MyVector<string>();
        MyVector<string> ipAddresses = new MyVector<string>();

        try
        {
            using (StreamReader reader = new StreamReader("input.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            for (int i = 0; i < lines.Count; i++)
            {
                FindAllIPAddresses(lines[i], ipAddresses);
            }

            using (StreamWriter writer = new StreamWriter("output.txt"))
            {
                for (int i = 0; i < ipAddresses.Count; i++)
                {
                    writer.WriteLine(ipAddresses[i]);
                }
            }
            Console.WriteLine($"Найдено {ipAddresses.Count} корректных IP-адресов.");
            Console.WriteLine("Результат записан в output.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл input.txt не найден.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}