using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Helpers;

public static class UzCyrLatConverter
{
    // -----------------------------
    // CYRILLIC → LATIN (Your map)
    // -----------------------------
    private static readonly Dictionary<string, string> _cyrToLat = new()
    {
        // Two-letter Cyrillic characters
        { "Ё", "Yo" }, { "ё", "yo" },
        { "Ю", "Yu" }, { "ю", "yu" },
        { "Я", "Ya" }, { "я", "ya" },
        { "Ш", "Sh" }, { "ш", "sh" },
        { "Ч", "Ch" }, { "ч", "ch" },
        { "Ғ", "G‘" }, { "ғ", "g‘" },
        { "Ў", "O‘" }, { "ў", "o‘" },
        { "Қ", "Q" },  { "қ", "q" },
        { "Ҳ", "H" },  { "ҳ", "h" },

        // Regular letters
        { "А", "A" }, { "а", "a" },
        { "Б", "B" }, { "б", "b" },
        { "В", "V" }, { "в", "v" },
        { "Г", "G" }, { "г", "g" },
        { "Д", "D" }, { "д", "d" },
        { "Е", "E" }, { "е", "e" },
        { "Ж", "J" }, { "ж", "j" },
        { "З", "Z" }, { "з", "z" },
        { "И", "I" }, { "и", "i" },
        { "Й", "Y" }, { "й", "y" },
        { "К", "K" }, { "к", "k" },
        { "Л", "L" }, { "л", "l" },
        { "М", "M" }, { "м", "m" },
        { "Н", "N" }, { "н", "n" },
        { "О", "O" }, { "о", "o" },
        { "П", "P" }, { "п", "p" },
        { "Р", "R" }, { "р", "r" },
        { "С", "S" }, { "с", "s" },
        { "Т", "T" }, { "т", "t" },
        { "У", "U" }, { "у", "u" },
        { "Ф", "F" }, { "ф", "f" },
        { "Х", "X" }, { "х", "x" },
        { "Э", "E" }, { "э", "e" },

        { "Ь", ""  }, { "ь", ""  },
        { "Ъ", ""  }, { "ъ", ""  },
    };

    // -----------------------------
    // LATIN → CYRILLIC
    // -----------------------------
    private static readonly Dictionary<string, string> _latToCyr = new()
    {
        // Multi-letter first (very important!)
        { "Yo", "Ё" }, { "yo", "ё" },
        { "Yu", "Ю" }, { "yu", "ю" },
        { "Ya", "Я" }, { "ya", "я" },
        { "Sh", "Ш" }, { "sh", "ш" },
        { "Ch", "Ч" }, { "ch", "ч" },
        { "G‘", "Ғ" }, { "g‘", "ғ" },
        { "O‘", "Ў" }, { "o‘", "ў" },

        // Single letters
        { "A", "А" }, { "a", "а" },
        { "B", "Б" }, { "b", "б" },
        { "D", "Д" }, { "d", "д" },
        { "E", "Е" }, { "e", "е" },
        { "F", "Ф" }, { "f", "ф" },
        { "G", "Г" }, { "g", "г" },
        { "H", "Ҳ" }, { "h", "ҳ" },
        { "I", "И" }, { "i", "и" },
        { "J", "Ж" }, { "j", "ж" },
        { "K", "К" }, { "k", "к" },
        { "L", "Л" }, { "l", "л" },
        { "M", "М" }, { "m", "м" },
        { "N", "Н" }, { "n", "н" },
        { "O", "О" }, { "o", "о" },
        { "P", "П" }, { "p", "п" },
        { "Q", "Қ" }, { "q", "қ" },
        { "R", "Р" }, { "r", "р" },
        { "S", "С" }, { "s", "с" },
        { "T", "Т" }, { "t", "т" },
        { "U", "У" }, { "u", "у" },
        { "V", "В" }, { "v", "в" },
        { "X", "Х" }, { "x", "х" },
        { "Y", "Й" }, { "y", "й" },
        { "Z", "З" }, { "z", "з" },
    };

    // =====================================
    // PUBLIC METHODS
    // =====================================

    // ---- CYRILLIC → LATIN ----
    public static string CyrillicToLatin(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        var sb = new StringBuilder(input.Length);

        foreach (char ch in input)
        {
            var s = ch.ToString();
            sb.Append(_cyrToLat.TryGetValue(s, out var latin) ? latin : s);
        }

        return sb.ToString();
    }

    // ---- LATIN → CYRILLIC ----
    public static string LatinToCyrillic(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        var sb = new StringBuilder();

        for (int i = 0; i < input.Length;)
        {
            string? match;

            // Try 2-letter match first (Sh, Ch, Yo, O‘, etc.)
            if (i + 1 < input.Length)
            {
                var two = input.Substring(i, 2);
                if (_latToCyr.TryGetValue(two, out match))
                {
                    sb.Append(match);
                    i += 2;
                    continue;
                }
            }

            // Try 3-letter match (O‘, G‘ where apostrophe is Unicode)
            if (i + 2 < input.Length)
            {
                var three = input.Substring(i, 3);
                if (_latToCyr.TryGetValue(three, out match))
                {
                    sb.Append(match);
                    i += 3;
                    continue;
                }
            }

            // Single-letter fallback
            var one = input[i].ToString();
            sb.Append(_latToCyr.TryGetValue(one, out match) ? match : one);
            i++;
        }

        return sb.ToString();
    }
}
