using System;
using System.Text.RegularExpressions;

namespace NotepadClone1.Services
{
    public class SearchService
    {
        public string ReplaceAll(string text, string pattern, string replacement, bool caseSensitive)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(pattern))
                return text;

            RegexOptions options = caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            return Regex.Replace(text, Regex.Escape(pattern), Regex.Escape(replacement).Replace("\\$", "$"), options);
        }
    }
}
