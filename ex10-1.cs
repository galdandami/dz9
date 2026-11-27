using System;

interface ICipher
{
    string Encode(string text);
    string Decode(string text);
}

class ACipher : ICipher
{
    private string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    public string Encode(string text)
    {
        return Shift(text, 1);
    }

    public string Decode(string text)
    {
        return Shift(text, -1);
    }

    private string Shift(string text, int step)
    {
        string result = "";
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int index = alphabet.IndexOf(char.ToLower(c));
            if (index == -1)
            {
                result += c;
            }
            else
            {
                int newIndex = (index + step + alphabet.Length) % alphabet.Length;
                char newChar = alphabet[newIndex];
                if (char.IsUpper(c))
                {
                    newChar = char.ToUpper(newChar);
                }
                result += newChar;
            }
        }
        return result;
    }
}

class BCipher : ICipher
{
    private string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    public string Encode(string text)
    {
        return Replace(text);
    }

    public string Decode(string text)
    {
        return Replace(text);
    }

    private string Replace(string text)
    {
        string result = "";
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int index = alphabet.IndexOf(char.ToLower(c));
            if (index == -1)
            {
                result += c;
            }
            else
            {
                char newChar = alphabet[alphabet.Length - 1 - index];
                if (char.IsUpper(c))
                {
                    newChar = char.ToUpper(newChar);
                }
                result += newChar;
            }
        }
        return result;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        ICipher a = new ACipher();
        string encodedA = a.Encode(text);
        Console.WriteLine("ACipher зашифровано: " + encodedA);
        Console.WriteLine("ACipher расшифровано: " + a.Decode(encodedA));

        ICipher b = new BCipher();
        string encodedB = b.Encode(text);
        Console.WriteLine("BCipher зашифровано: " + encodedB);
        Console.WriteLine("BCipher расшифровано: " + b.Decode(encodedB));
    }
}
