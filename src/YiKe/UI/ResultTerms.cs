using System;
using System.Linq;
using System.Text.RegularExpressions;
using YiKe.Data;

namespace YiKe.UI;

internal static class ResultTerms
{
    const string JapaneseCharacters = @"\u3005\u3041-\u309f\u30a1-\u30ff\u3400-\u4dbf\u4e00-\u9fff";
    const string Letter = @"[\p{L}\p{M}-[" + JapaneseCharacters + "]]";
    const string Word = Letter + "+(?:['’-]" + Letter + "+)*";
    static readonly Regex Words = new(Word);
    static readonly Regex JapaneseAndWords = new("(?<japanese>[" + JapaneseCharacters + "])|" + Word);
    static readonly Regex JapaneseCharacter = new("[" + JapaneseCharacters + "]");

    internal static MatchCollection Matches(string text, string language) =>
        (language.StartsWith("日语", StringComparison.Ordinal) ? JapaneseAndWords : Words).Matches(text);

    internal static (int Start, int Length) Resolve(string text, Match match, StudyDictionaryPack[] packs)
    {
        if (!match.Groups["japanese"].Success) return (match.Index, match.Length);
        var dictionary = packs.FirstOrDefault(pack => pack.Code == "ja" && pack.Installed);
        if (dictionary is null) return (match.Index, match.Length);

        const int maxLength = 12;
        int at = match.Index, start = at, end = at + 1;
        while (start > 0 && at - start < maxLength - 1 && JapaneseCharacter.IsMatch(text.AsSpan(start - 1, 1))) start--;
        while (end < text.Length && end - at < maxLength && JapaneseCharacter.IsMatch(text.AsSpan(end, 1))) end++;
        for (int length = Math.Min(maxLength, end - start); length > 0; length--)
            for (int first = Math.Min(at, end - length); first >= start && first + length > at; first--)
                if (dictionary.Find(text.Substring(first, length)) is not null) return (first, length);
        return (at, match.Length);
    }
}
